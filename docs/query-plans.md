\# Issue 7 - SQL Query Plans and Performance Optimization



\## 1. Overview



This document records the SQL query optimization performed

for Issue #7: Trending and Feed Health Views.



The implementation includes:



\- dbo.vw\_TrendingStories

\- dbo.vw\_FeedHealth

\- dbo.sp\_ReaderTopCategories

\- Composite indexes for query optimization

\- Feed health tracking counters

\- SQL versus LINQ integration tests

\- Migration rollback and reapply verification



\## 2. Testing Environment



\- Database: Microsoft SQL Server 2022

\- Environment: Docker Desktop

\- Framework: ASP.NET Core / .NET 10

\- ORM: Entity Framework Core

\- Execution plans: SET SHOWPLAN\_TEXT ON

\- Performance measurement: SET STATISTICS IO ON

\- Execution timing: SET STATISTICS TIME ON



\### Test Dataset



| Table | Records |

|---|---:|

| Sources | 20 |

| Categories | 5 |

| Readers | 1000 |

| Stories | 1000 |

| Articles | 5000 |

| Interactions | 20000 |



Synthetic test data was used for local benchmarking.



\## 3. Query 1 - Recent Story Reads



\### SQL Query



```sql

SELECT

&#x20;   StoryId,

&#x20;   COUNT(\*) AS ReadsLast6Hours

FROM dbo.Interactions

WHERE Kind = 'Read'

&#x20; AND CreatedAt >= DATEADD(HOUR, -6, SYSDATETIMEOFFSET())

&#x20; AND CreatedAt <= SYSDATETIMEOFFSET()

GROUP BY StoryId;

```



\### Old Execution Plan



```text

Compute Scalar

&#x20; Stream Aggregate

&#x20;   Sort (StoryId)

&#x20;     Clustered Index Scan (PK\_Interactions)

```



The original query scanned the clustered index and

filtered records by interaction kind and creation time.



\### New Index



```sql

CREATE INDEX IX\_Interactions\_Kind\_CreatedAt\_StoryId

ON dbo.Interactions (Kind, CreatedAt, StoryId);

```



\### New Execution Plan



```text

Compute Scalar

&#x20; Stream Aggregate

&#x20;   Sort

&#x20;     Index Seek

&#x20;       IX\_Interactions\_Kind\_CreatedAt\_StoryId

```



The new index allows SQL Server to seek directly to

Read interactions within the required time range.



\### Performance Results



| Metric | Before | After |

|---|---:|---:|

| Logical reads | 238 | 14 |

| CPU time | 4 ms | 4 ms |

| Elapsed time | 3 ms | 1 ms |



Logical read reduction: 94.12%.



\## 4. Query 2 - Distinct Sources Per Story



\### SQL Query



```sql

SELECT

&#x20;   StoryId,

&#x20;   COUNT(DISTINCT SourceId) AS SourceCount

FROM dbo.Articles

GROUP BY StoryId;

```



\### Old Execution Plan



```text

Compute Scalar

&#x20; Stream Aggregate

&#x20;   Sort (Distinct StoryId, SourceId)

&#x20;     Clustered Index Scan (PK\_Articles)

```



The original execution plan scanned the clustered index

and required an additional sorting operation.



\### New Index



```sql

CREATE INDEX IX\_Articles\_StoryId\_SourceId

ON dbo.Articles (StoryId, SourceId);

```



\### New Execution Plan



```text

Compute Scalar

&#x20; Stream Aggregate (StoryId)

&#x20;   Stream Aggregate (StoryId, SourceId)

&#x20;     Index Scan

&#x20;       IX\_Articles\_StoryId\_SourceId

```



The composite index provides the required ordering

and eliminates the additional sort operation.



An index scan is appropriate because this query

aggregates records across all stories.



\### Performance Results



| Metric | Before | After |

|---|---:|---:|

| Logical reads | 202 | 36 |

| CPU time | 8 ms | 0 ms |

| Elapsed time | 7 ms | 1 ms |



Logical read reduction: 82.18%.



\## 5. Query 3 - Articles Published by a Source



\### SQL Query



```sql

SELECT

&#x20;   SourceId,

&#x20;   COUNT(\*) AS ItemsPerDay

FROM dbo.Articles

WHERE SourceId =

(

&#x20;   SELECT TOP (1) Id

&#x20;   FROM dbo.Sources

&#x20;   ORDER BY Id

)

AND PublishedAt >= DATEADD(DAY, -1, SYSDATETIMEOFFSET())

AND PublishedAt <= SYSDATETIMEOFFSET()

GROUP BY SourceId;

```



\### Old Execution Plan



```text

Compute Scalar

&#x20; Stream Aggregate

&#x20;   Nested Loops

&#x20;     Top

&#x20;       Clustered Index Scan (PK\_Sources)

&#x20;     Hash Match (Aggregate)

&#x20;       Clustered Index Scan (PK\_Articles)

```



The original query scanned the Articles clustered index

to identify articles published within the time range.



\### New Index



```sql

CREATE INDEX IX\_Articles\_SourceId\_PublishedAt

ON dbo.Articles (SourceId, PublishedAt);

```



\### New Execution Plan



```text

Compute Scalar

&#x20; Stream Aggregate

&#x20;   Nested Loops

&#x20;     Top

&#x20;       Clustered Index Scan (PK\_Sources)

&#x20;     Index Seek

&#x20;       IX\_Articles\_SourceId\_PublishedAt

```



The new composite index supports filtering by SourceId

and the PublishedAt date range.



\### Performance Results



| Metric | Before | After |

|---|---:|---:|

| Articles logical reads | 202 | 4 |

| Sources logical reads | 2 | 2 |

| Total logical reads | 204 | 6 |

| CPU time | 4 ms | 0 ms |

| Elapsed time | 1 ms | 0 ms |



Logical read reduction: 97.06%.



\## 6. Overall Performance Comparison



| Query | Before | After | Reduction |

|---|---:|---:|---:|

| Recent story reads | 238 | 14 | 94.12% |

| Distinct sources | 202 | 36 | 82.18% |

| Articles per source | 204 | 6 | 97.06% |

| Total logical reads | 644 | 56 | 91.30% |



Total CPU time decreased from 16 ms to 4 ms.



Total measured elapsed time decreased from 11 ms to 2 ms.



These results are from a single local benchmark run

using synthetic data and are not production guarantees.



A reported time of 0 ms indicates that execution time

was below the measurement resolution.



The execution plans above are condensed representations

of the captured SHOWPLAN\_TEXT output.



Performance measurements used a fixed benchmark

timestamp and OPTION (RECOMPILE), while the displayed

execution-plan queries used SYSDATETIMEOFFSET().



\## 7. SQL Objects



\### vw\_TrendingStories



Returns:



\- StoryId

\- Headline

\- CategoryId

\- Status

\- SourceCount

\- ReadsLast6Hours



SourceCount represents all distinct sources associated

with the story.



ReadsLast6Hours counts Read interactions within the

previous six hours.



\### vw\_FeedHealth



Returns:



\- SourceId

\- Name

\- FeedUrl

\- Health

\- LastSuccessAt

\- ConsecutiveFailures

\- ItemsPerDay



ItemsPerDay counts articles published within the

previous 24 hours.



\### sp\_ReaderTopCategories



Accepts a ReaderId of type UNIQUEIDENTIFIER.



Returns the reader's top three categories ranked by

interaction count.



All interaction types currently have equal weight.



Category name and category ID provide deterministic

tie-breaking.



\## 8. Migration Management



Migration:



20261226224555\_AddTrendingAndFeedHealth



The Up method:



\- Adds feed health columns.

\- Creates composite indexes.

\- Creates both SQL views.

\- Creates the stored procedure.



The Down method:



\- Removes the stored procedure and views.

\- Removes the new indexes.

\- Removes feed health columns.

\- Restores the original article indexes.



Rollback and reapplication were verified using an

isolated SQL Server Testcontainers database.



\## 9. Test Verification



\### Unit Tests



SourceTests: 9 passed, 0 failed.



\### Integration Tests



| Test | Result |

|---|---|

| Database\_AllMigrationsApplied | Passed |

| TrendingStories\_MatchesLinq | Passed |

| FeedHealth\_MatchesLinq | Passed |

| ReaderTopCategories\_MatchesLinq | Passed |

| Migration\_CanRollbackAndReapply | Passed |



Total targeted integration tests: 5 passed, 0 failed.



SQL view and stored procedure results were compared

against equivalent LINQ queries.



\### Build and Formatting



\- Release build: Passed

\- Code formatting verification: Passed

\- Complete backend test suite: 68 passed, 0 failed, 0 skipped

\- GitHub CI verification: Pending## 10. Implementation Notes



\- Read interactions are unique per reader, story and

&#x20; interaction type under the existing composite key.

\- Repeated reads by the same reader are not counted

&#x20; as separate events.

\- ItemsPerDay measures publication time, not ingestion time.

\- Feed health counters must be updated by the ingestion

&#x20; pipeline during successful and failed feed operations.

\- The current failure policy marks the source as Degraded.

&#x20; No automatic Unavailable threshold is defined.

\- Distinct source counts are not restricted to six hours.



\## 11. Conclusion



The composite indexes significantly reduced logical reads

for all three benchmark queries.



The recent-read and source-specific article queries

now use index seeks.



The distinct-source aggregation uses an ordered index

scan without the original sorting operation.



The implementation has passed targeted unit tests,

SQL versus LINQ integration tests, migration rollback

testing and local build and formatting checks.


using NewsSnap.Domain.Entities;

namespace NewsSnap.UnitTests;

public sealed class CommentTests
{
    [Fact]
    public void Create_TrimsText()
    {
        var comment = Comment.Create(Guid.NewGuid(), Guid.NewGuid(), "  good summary  ");

        Assert.Equal("good summary", comment.Text);
        Assert.False(comment.IsRemoved);
    }

    [Fact]
    public void Create_RejectsEmptyText()
    {
        Assert.Throws<ArgumentException>(
            () => Comment.Create(Guid.NewGuid(), Guid.NewGuid(), "   "));
    }

    [Fact]
    public void Create_RejectsTextOverLimit()
    {
        var text = new string('a', Comment.MaxTextLength + 1);

        Assert.Throws<ArgumentException>(
            () => Comment.Create(Guid.NewGuid(), Guid.NewGuid(), text));
    }

    [Fact]
    public void Remove_Twice_KeepsFirstTime()
    {
        var comment = Comment.Create(Guid.NewGuid(), Guid.NewGuid(), "spam");

        comment.Remove();
        var first = comment.RemovedAt;
        comment.Remove();

        Assert.True(comment.IsRemoved);
        Assert.Equal(first, comment.RemovedAt);
    }
}

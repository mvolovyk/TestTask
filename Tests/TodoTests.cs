using Xunit;
using M.Volovyk_TestTask.Models;

namespace M.Volovyk_TestTask.Tests;

public class TodoTests
{
    [Fact]
    public void New_Todo_Defaults()
    {
        var t = new Todo();
        Assert.False(t.IsDone);
        Assert.InRange(t.PercentComplete, 0, 100);
        Assert.NotNull(t.Title);
    }
}

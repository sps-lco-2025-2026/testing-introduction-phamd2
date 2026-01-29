namespace Geometry.Tests;
using Geometry.Lib;
// add new project reference 
[TestClass]
public sealed class TriangleTests
{
    Triangle _pythagorean;
    [TestInitialize]
    public void Setup()
    {
        _pythagorean = new(3,4,5);
    }

    [TestMethod]
    public void Invalid()
    {
        Triangle inv = new(1,2,10);
        Assert.IsFalse(inv.isValid());
    }

    [TestMethod]

    public void RightAngled()
    {
        Assert.IsTrue(_pythagorean.isRightAngled());
        Assert.IsFalse(_pythagorean.isEquilateral());
    }


    [DataRow(3,4,5,6)]
    public void Area(int a, int b, int c, int d)
    {
        Triangle tr = new(a,b,c);
        Assert.AreEqual(tr.Area(), 6);
    }

    [TestCleanup]
    public void Teardown()
    {
        // do anything here to clean up afterwards
    }
}
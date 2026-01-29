namespace Geometry.Tests;

// add new project reference 
using Geometry.Lib;
using Geometry.ShapeManagement;

// use the test tab on the right 
[TestClass]
public sealed class InterfaceTest
{
    [TestMethod]
    public void testing()
    {
       IShape sq = new Square(6);
    }   
}

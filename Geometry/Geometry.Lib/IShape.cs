using System;

namespace Geometry.ShapeManagement 
{
    public interface IShape : IComparable<IShape>, IEquatable<IShape>
    {
        double Perimeter();
        double Area(); 
        int Sides { get; }
    }
}


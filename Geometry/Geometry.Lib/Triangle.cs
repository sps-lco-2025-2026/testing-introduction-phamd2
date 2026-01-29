using Geometry.ShapeManagement;

namespace Geometry.Lib;

public class Triangle : IShape
{
    private string _name;

    private List<int> _sides = new List<int>();
    public string Name
    {
        get
        {
            return _name;
        }
        set
        {
            _name = value;
        }
    }

    public void SetName(string newName)
    {
        _name = newName;
    }
    public string _getname;
    public Triangle()
    {
        _name = "default";
    }

    public override string ToString()
    {
        return $"triangle; {_name}";
    }
        
    


        public Triangle(int a, int b, int c)
        {
            _sides = [a,b,c];
        }


        public bool isValid()
        {
            return (_sides.Sum() - _sides.Max()) > _sides.Max();
        }

        public bool isRightAngled()
        {
            return ((Math.Pow(_sides[0], 2)) + (Math.Pow(_sides[1], 2)) + (Math.Pow(_sides[2], 2)) - (Math.Pow(_sides.Max(), 2))) == Math.Pow(_sides.Max(), 2);
        }

        public bool isEquilateral()
        {
            return (_sides[0] == _sides[1] && _sides[1] ==_sides[2]);
        }

        public bool isIsosceles()
        {
            return (_sides[0] == _sides[1] && _sides[1] != _sides[2] || _sides[2] == _sides[1] && _sides[1] != _sides[0] || _sides[0] == _sides[2] && _sides[2] != _sides[1]);
        }

        public double Area()
        {
            double s = (_sides[0] + _sides[1] + _sides[2])/2;
            return (Math.Sqrt(s*(s-_sides[0])*(s-_sides[1])*(s-_sides[2])));

        }

        public List<int> ThreeSides()
        {
            return _sides;
        }

        public List<double> ThreeAngles()
        {   
            double a = _sides[0];
            double b = _sides[1];
            double c = _sides[2];
            double A = Math.Acos(b*b + c*c - a*a)/(2*b*c);
            double B = Math.Acos(a*a + c*c - b*b)/(2*a*c);
            double C = Math.Acos(a*a + c*c - b*b)/(2*b*a);
            return [A,B,C];
        }

        public bool isCongruent(Triangle t2)
        {
            List<int> st1 = [_sides[0], _sides[1], _sides[2]];
            st1.Sort();
            List<int> st2 = t2._sides.OrderBy(x => x).ToList();
            return st1[0] == st2[0] && st1[1] == st2[1] && st1[2] == st2[2];
        }

}


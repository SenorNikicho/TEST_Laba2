using NUnit.Framework;
using NSFunctions;
namespace Tests
{
    public class Ro
    {
        public static double R(double x)
        {
            return Math.Round(x, 10);
        }
    }

    [TestFixture]
    public class PowTests
    {
        [Test]
        public void Test1()
        {
            Assert.That(64, Is.EqualTo(Functions.Pow(4, 3)));
        }
        [Test]
        public void Test2()
        {
            Assert.That(0, Is.EqualTo(Functions.Pow(0, 3)));
        }
        [Test]
        public void Test3()
        {
            Assert.That(0.125, Is.EqualTo(Functions.Pow(2, -3)));
        }
    }
    
    public class AbsTests
    {
        [Test]
        public void Test1()
        {
            Assert.That(432, Is.EqualTo(Functions.Abs(-432)));
        }
        [Test]
        public void Test2()
        {
            Assert.That(34, Is.EqualTo(Functions.Abs(34)));
        }
        [Test]
        public void Test3()
        {
            Assert.That(0, Is.EqualTo(Functions.Abs(-0)));
        }
    }

    public class SqrtTests
    {
        [Test]
        public void Test1()
        {
            Assert.That(16, Is.EqualTo(Ro.R(Functions.Sqrt(256))));
        }
        [Test]
        public void Test2()
        {
            Assert.That(0.5, Is.EqualTo(Ro.R(Functions.Sqrt(0.25))));
        }
        [Test]
        public void Test3()
        {
            Assert.That(1.7320508076, Is.EqualTo(Ro.R(Functions.Sqrt(3))));
        }
    }

    public class SinTests
    {
        [Test]
        public void Test1()
        {
            Assert.That(1, Is.EqualTo(Ro.R(Functions.Sin(Math.PI / 2))));
        }
        [Test]
        public void Test2()
        {
            Assert.That(0, Is.EqualTo(Ro.R(Functions.Sin(0))));
        }
        [Test]
        public void Test3()
        {
            Assert.That(0.8660254038, Is.EqualTo(Ro.R(Functions.Sin(Math.PI / 3))));
        }
    }

    public class CosTests
    {
        [Test]
        public void Test1()
        {
            Assert.That(-1, Is.EqualTo(Ro.R(Functions.Cos(Math.PI))));
        }
        [Test]
        public void Test2()
        {
            Assert.That(0, Is.EqualTo(Ro.R(Functions.Cos(Math.PI / 2))));
        }
        [Test]
        public void Test3()
        {
            Assert.That(0.7071067812, Is.EqualTo(Ro.R(Functions.Cos(Math.PI / 4))));
        }
    }

    public class LogTests
    {
        [Test]
        public void Test1()
        {
            Assert.That(1, Is.EqualTo(Ro.R(Functions.Log(Math.E))));
        }
        [Test]
        public void Test2()
        {
            Assert.That(0, Is.EqualTo(Ro.R(Functions.Log(1))));
        }
        [Test]
        public void Test3()
        {
            Assert.That(1.6094379124, Is.EqualTo(Ro.R(Functions.Log(5))));
        }
    }

    public class MainFuncTests
    {
        [Test]
        public void Test1()
        {
            Assert.That(0.0695732463, Is.EqualTo(Ro.R(Functions.Function(2)))); // сработает вторая функция
        }
        [Test]
        public void Test2()
        {
            Assert.That(0.5775757216, Is.EqualTo(Ro.R(Functions.Function(5)))); // сработает вторая функция
        }
        [Test]
        public void Test3()
        {
            Assert.That(0.001056264, Is.EqualTo(Ro.R(Functions.Function(-3)))); // сработает первая функция
        }
    }

    public class IntegrationTests
    {
        [Test]
        public void LogSqrt1() // Log(Sqrt(x))
        {
            Assert.That(1, Is.EqualTo(Ro.R(Functions.Log(Functions.Sqrt(Math.E*Math.E)))));
        }
        [Test]
        public void LogSqrt2()
        {
            Assert.That(0.8047189562, Is.EqualTo(Ro.R(Functions.Log(Functions.Sqrt(5)))));
        }
        [Test]
        public void LogSqrt3()
        {
            Assert.That(2.1972245773, Is.EqualTo(Ro.R(Functions.Log(Functions.Sqrt(81)))));
        }
        [Test]
        public void LogPow1() // Log(x)^y
        {
            Assert.That(3.7865663082, Is.EqualTo(Ro.R(Functions.Pow(Functions.Log(7), 2))));
        }
        [Test]
        public void LogPow2()
        {
            Assert.That(0.2308350986, Is.EqualTo(Ro.R(Functions.Pow(Functions.Log(0.5), 4))));
        }
        [Test]
        public void LogPow3()
        {
            Assert.That(0.0040962072, Is.EqualTo(Ro.R(Functions.Pow(Functions.Log(2), 15))));
        }
        [Test]
        public void SqrtSin2xCosx2_1() // Sqrt(Sin(x)^2 + Cos(x^2))
        {
            Assert.That(1.098455003, Is.EqualTo(Ro.R(Functions.Sqrt(Functions.Pow(Functions.Sin(Math.PI / 3), 2) + Functions.Cos(Functions.Pow(Math.PI / 3, 2))))));
        }
        [Test]
        public void SqrtSin2xCosx2_2()
        {
            Assert.That(1, Is.EqualTo(Ro.R(Functions.Sqrt(Functions.Pow(Functions.Sin(0), 2) + Functions.Cos(Functions.Pow(0, 2))))));
        }
        [Test]
        public void SqrtSin2xCosx2_3()
        {
            Assert.That(0.4677479106, Is.EqualTo(Ro.R(Functions.Sqrt(Functions.Pow(Functions.Sin(Math.PI/2), 2) + Functions.Cos(Functions.Pow(Math.PI/2, 2))))));
        }
    }
}
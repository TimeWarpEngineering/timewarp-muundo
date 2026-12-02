namespace Alpha
{
  public class Animal
  {
  }

  public class Box<T>
  {
  }
}

namespace Alpha.Nested
{
  public class Inner
  {
  }
}

namespace Gamma
{
  public interface IBark
  {
  }
}

namespace Delta
{
  public sealed class MarkerAttribute : System.Attribute
  {
  }
}

namespace Epsilon
{
  public class Item
  {
  }
}

namespace Zeta
{
  public class Unused
  {
  }
}

namespace Beta
{
  using Zeta;
  using static Zeta.Unused;

  [Delta.Marker]
  public class Dog : Alpha.Animal, Gamma.IBark
  {
    public Alpha.Box<Epsilon.Item> Box;
    public System.Collections.Generic.List<int> Numbers;
    public Alpha.Animal Rename(Alpha.Animal animal) => animal;
    public void Body()
    {
      Alpha.Animal created = new();
    }
  }
}

namespace CycleA
{
  public class A
  {
    public CycleB.B Friend;
  }
}

namespace CycleB
{
  public class B
  {
    public CycleA.A Friend;
  }
}

namespace Shared
{
  public class FromApp
  {
  }
}

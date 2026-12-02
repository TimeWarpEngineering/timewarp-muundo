namespace Alpha
{
  public class Animal
  {
  }

  public class Box<T>
  {
  }

  public class Key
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

namespace Iota
{
  public class Token
  {
  }
}

namespace Mu
{
  public class Key
  {
  }
}

namespace Kappa
{
  public class Slot
  {
  }

  public static class Limits
  {
    public const int Max = 4;
  }
}

namespace Sigma
{
  public struct Slot
  {
  }

  public static class Limits
  {
    public const int Max = 4;
  }
}

namespace Nu
{
  public class Signal
  {
  }
}

namespace Theta
{
  public class Made
  {
  }
}

namespace Rho
{
  public class Widget
  {
  }
}

namespace Tau
{
  public static class Counter
  {
    public static int Value => 1;
  }
}

namespace Upsilon
{
  public class Mark
  {
  }
}

namespace Phi
{
  public class Mark
  {
  }
}

namespace Chi
{
  public class Mark
  {
  }
}

namespace Psi
{
  public class Boom : System.Exception
  {
  }
}

namespace Omega
{
  public class Unit
  {
  }
}

namespace Xi
{
  public delegate void AlarmHandler();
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
    public event Xi.AlarmHandler Rung;
    public System.Collections.Generic.List<Iota.Token>.Enumerator LeftOfQualified;
    public System.Collections.Generic.Dictionary<Mu.Key, int>.KeyCollection LeftArguments;
    public Kappa.Slot[] RankSized = new Kappa.Slot[Kappa.Limits.Max];
    public Alpha.Animal Rename(Alpha.Animal animal) => animal;

    public void Body()
    {
      Alpha.Animal created = new();
      _ = created;
      Rung?.Invoke();
    }

    public void Stack()
    {
      System.Span<Sigma.Slot> buffer = stackalloc Sigma.Slot[Sigma.Limits.Max];
      _ = buffer.Length;
    }

    public unsafe void Pointer()
    {
      delegate*<Nu.Signal, void> pointer = default;
      _ = pointer;
    }

    public Theta.Made Supply() => new();

    public void Inferred()
    {
      var hidden = Supply();
      foreach (var step in System.Array.Empty<Theta.Made>())
      {
        _ = step;
      }

      Take(out var discarded);
      _ = discarded;
      var (left, right) = (hidden, hidden);
      _ = left;
      _ = right;
    }

    private void Take(out Theta.Made made) => made = new();

    public void Create()
    {
      Rho.Widget widget = new Rho.Widget();
      _ = widget;
    }

    public void StaticAccess()
    {
      int number = Tau.Counter.Value;
      _ = number;
    }

    public void TypeOf()
    {
      System.Type kind = typeof(Upsilon.Mark);
      _ = kind;
    }

    public void Cast()
    {
      object box = null;
      Phi.Mark casted = (Phi.Mark)box;
      _ = casted;
    }

    public void IsPattern(object box)
    {
      bool matched = box is Chi.Mark;
      _ = matched;
    }

    public void CatchType()
    {
      try
      {
      }
      catch (Psi.Boom boom)
      {
        _ = boom.Message;
      }
    }

    public void GenericArgument()
    {
      Identity<Omega.Unit>(default);
    }

    private static T Identity<T>(T value) => value;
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

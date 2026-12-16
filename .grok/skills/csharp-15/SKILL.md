---
name: csharp-15
description: "Use C# 15 on LivingMessiah net11.0 projects: unions, closed hierarchies, collection-expression with(...) arguments, extension indexers, and labeled break/continue. Use when the user runs /csharp-15, or when writing new C# on net11.0 after the .NET 11 bump. Do not restyle existing files. Api and ShabbatPdf stay on net8 / C# 12."
---

# C# 15 on LivingMessiah

C# 15 is the default language for `net11.0`. Do not set `<LangVersion>` unless the user asks. Do not enable the memory-safety preview (`preview` language version or `updated-memory-safety-rules`).

Use these features in **new** code when they simplify the code. Do not rewrite existing files for style.

`Api/` and `ShabbatPdf/` target `net8.0` (Api pins `LangVersion` 12.0). Do not use C# 15 syntax there.

## Unions

A value that is one of a declared set of case types. Implicit conversion from each case; `switch` expressions must be exhaustive.

```csharp
public sealed record Product(int Id, string Name);
public sealed record ProductNotFound(int Id);
public union ProductLookup(Product, ProductNotFound);

string message = result switch
{
    Product product => $"Found {product.Name}",
    ProductNotFound missing => $"No product with ID {missing.Id}",
};
```

Prefer a union when returning or storing a closed set of outcomes. Prefer a closed hierarchy when you own the inheritance tree.

## Closed hierarchies

`closed` on a class limits direct derivation to the declaring assembly and makes switches over direct descendants exhaustive. A `closed` class is implicitly abstract; do not also mark it `sealed`, `static`, or `abstract`.

```csharp
public closed record class GateState;
public record class Closed : GateState;
public record class Open(float Percent) : GateState;

string Describe(GateState state) => state switch
{
    Closed => "closed",
    Open(var percent) => $"{percent}% open",
};
```

## Collection expression arguments

First element `with(...)` passes constructor or factory arguments (capacity, comparer).

```csharp
HashSet<string> names =
    [with(StringComparer.OrdinalIgnoreCase), "Alice", "ALICE", "Bob"];
```

## Extension indexers

Declare indexers in an `extension` block with a named receiver.

```csharp
public static class SequenceIndexer
{
    extension(IEnumerable<int> sequence)
    {
        public int this[int index] => sequence.ElementAt(index);
    }
}
```

## Labeled `break` and `continue`

Label the enclosing loop or `switch`. `continue outer` starts the next outer iteration; `break outer` exits that construct. Unlabeled `break`/`continue` still target the innermost statement.

```csharp
outer: for (int row = 0; row < grid.Height; row++)
{
    for (int column = 0; column < grid.Width; column++)
    {
        if (grid[row, column].IsBlocked)
            continue outer;
        if (grid[row, column].IsGoal)
            break outer;
    }
}
```

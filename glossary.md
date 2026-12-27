# Glossary

Shared meanings for words this repository uses.

When an agent or reviewer has to ask what a term or acronym means, or sees one used two ways, the definition goes into `glossary.md` in the same PR.

## Terms

| Term | Meaning |
|------|---------|
| Muundo | Swahili for structure. This library: the projects and packages a .NET solution declares, as data. |
| Observed graph | The nodes and edges reported by `SolutionReader` for projects and packages or by `NamespaceReader` for namespaces. |
| Source package | A NuGet package whose source compiles into the consumer and that adds no `lib` assembly. The edge kind is `SourcePackage`. |
| NuGet | The package system a `PackageReference` names. A package id such as `Shouldly` is a NuGet id. |

## Acronyms

| Acronym | Expansion |
|---------|-----------|

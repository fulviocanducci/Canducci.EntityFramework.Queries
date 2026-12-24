# Code Style Guidelines

This document defines the coding conventions used by Canducci.EntityFramework.Queries.

The guidelines are based on the official Microsoft C# and .NET conventions, with project-specific rules where consistency or maintainability requires them.

## 1. General Principles

- Follow the official Microsoft C# coding conventions whenever this document does not define a project-specific rule.
- Prefer simple, readable, explicit, and maintainable code.
- Avoid unnecessary abstractions, complexity, and dependencies.
- Keep methods focused on a single responsibility.
- Use .NET and Entity Framework Core APIs instead of reimplementing existing framework functionality.
- Preserve compatibility with the target frameworks supported by the project.

## 2. Naming Conventions

- Use `PascalCase` for namespaces, types, interfaces, methods, properties, events, and public constants.
- Use `camelCase` for local variables and method parameters.
- Prefix interface names with `I`.
- Use meaningful names that describe intent and behavior.
- Avoid abbreviations unless they are widely understood in the .NET ecosystem.
- Use descriptive generic type parameter names when they improve readability (for example, `TEntity`, `TKey`, and `TValue`).

## 3. Formatting and Indentation

- Use four spaces for indentation. Do not use tabs.
- Use one statement per line.
- Use braces for all control-flow blocks, including single-line blocks.
- Place opening braces on a new line (Allman style).
- Keep expressions and method calls on one line when reasonably readable.
- Separate logical sections with blank lines.
- Do not add unnecessary blank lines or whitespace.
- Use UTF-8 encoding.

## 4. Types, Classes, and Members

- Prefer explicit access modifiers for types and members.
- Keep types focused and cohesive.
- Use `sealed` when inheritance is not intended and sealing provides a clear design benefit.
- Prefer the simplest suitable C# type.
- Prefer primitive .NET types for entity properties and query values unless a domain-specific type is necessary.
- Avoid mutable static state.
- Keep implementation details private and expose only the required public API.

## 5. Properties and Fields

- Prefer properties over public fields.
- Use auto-properties when no additional behavior is required.
- Use `readonly` for fields that should only be assigned during initialization.
- Use constants for compile-time constant values.
- Avoid exposing setters when callers do not need to modify a value.

## 6. Control Flow

- Always use braces with `if`, `else`, `for`, `foreach`, `while`, and other control-flow statements.
- Prefer early returns when they make the main execution path clearer.
- Avoid deeply nested conditionals.
- Use pattern matching and switch expressions when they improve clarity.
- Do not use exceptions for normal control flow.

## 7. Async Programming

- Use the `async` and `await` keywords for asynchronous operations.
- Add the `Async` suffix to asynchronous method names.
- Accept and propagate `CancellationToken` in asynchronous public APIs when the underlying operation supports cancellation.
- Pass the received cancellation token to downstream asynchronous operations.
- Do not use `.Result`, `.Wait()`, or blocking calls to consume asynchronous operations.
- Avoid unnecessary `Task.Run` calls in library code.

## 8. Nullable Reference Types

- Enable nullable reference types when supported by the project configuration.
- Represent optional values explicitly through nullable annotations.
- Do not suppress nullable warnings without a clear and documented reason.
- Validate public API arguments when required by the method contract.

## 9. LINQ and Entity Framework Core

- Prefer query expressions or method syntax according to readability; use method syntax when it keeps extension APIs consistent.
- Keep query expressions readable and avoid unnecessary intermediate materialization.
- Do not call `ToList`, `ToArray`, or similar materialization methods before the query needs to be executed.
- Keep query operations composable and allow Entity Framework Core to translate expressions to SQL.
- Avoid client-side evaluation when the operation can be translated by the database provider.
- Do not access navigation properties or execute additional queries inside loops when this can cause N+1 queries.
- Use `AsNoTracking` for read-only queries when appropriate.
- Do not introduce provider-specific behavior into general query extensions unless it is explicitly part of the API contract.
- Prefer expression trees when an extension must compose with an Entity Framework Core query.
- Preserve the original `IQueryable<TEntity>` pipeline whenever possible.

## 10. XML Documentation

- Add XML documentation to public types and members.
- Describe the purpose, parameters, return value, and relevant exceptions.
- Use `<typeparam>` for generic type parameters.
- Use `<param>` for method parameters and `<returns>` for return values.
- Include practical examples when they clarify non-obvious API behavior.

## 11. Exception Handling

- Throw specific exception types that accurately describe the error.
- Use argument validation for invalid public API inputs.
- Do not catch exceptions unless the code can handle them, add useful context, or perform required cleanup.
- Preserve the original exception when rethrowing; use `throw;` instead of `throw ex;`.
- Do not silently ignore exceptions.

## 12. Performance and Resource Management

- Avoid unnecessary allocations, enumerations, and query materialization.
- Prefer efficient framework APIs and database-side operations.
- Be aware of deferred execution when working with `IEnumerable<T>` and `IQueryable<T>`.
- Do not trade readability for speculative micro-optimizations.
- Dispose resources that implement `IDisposable` when ownership belongs to the current scope; prefer `using` declarations or statements.

## 13. Public API Compatibility

- Treat public APIs as a compatibility contract.
- Avoid breaking changes unless they are intentional and properly documented.
- Prefer adding overloads or new APIs over changing existing behavior.
- Keep method names, parameter names, and behavior consistent across related extension methods.
- Ensure new APIs are covered by tests.

## 14. Testing

- Add tests for new public behavior and bug fixes.
- Include success cases, boundary cases, and invalid-input cases where applicable.
- Keep tests deterministic and independent.
- Use descriptive test names that communicate the expected behavior.

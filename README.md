# Unit Testing POC

A comprehensive **Proof of Concept** for unit testing in C#. This repository covers essential unit testing concepts using **xUnit**, **Moq**, and **FluentAssertions** — ideal for learning or as a reference implementation.

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)](https://dot.net)
[![xUnit](https://img.shields.io/badge/xUnit-2.5-512BD4)](https://xunit.net)
[![License](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)

---

## 📋 Table of Contents

- [Overview](#overview)
- [Topics Covered](#topics-covered)
- [Project Structure](#project-structure)
- [Getting Started](#getting-started)
- [Running Tests](#running-tests)
- [Key Packages](#key-packages)
- [Best Practices](#best-practices)

---

## Overview

This POC demonstrates unit testing best practices in .NET with hands-on examples. Each test file focuses on a specific concept, from basic assertions to advanced mocking techniques.

---

## Topics Covered

| Topic | Description | Test File |
|-------|-------------|-----------|
| **Basic Assertions** | `[Fact]`, Arrange-Act-Assert pattern | `CalculatorTests` |
| **Parameterized Tests** | `[Theory]`, `[InlineData]` | `CalculatorTests`, `StringHelperTests` |
| **MemberData** | Test data from properties | `StringHelperTests` |
| **ClassData** | Test data from `TheoryData` classes | `TestFixtureTests` |
| **Exception Testing** | `Throw<>()`, `ThrowAsync<>()` | `ValidatorTests`, `AsyncServiceTests` |
| **Mocking (Moq)** | Setup, Verify, ReturnsAsync | `OrderServiceTests` |
| **Advanced Mocking** | `It.IsAny`, Callback, SetupSequence | `MockingAdvancedTests` |
| **Async Testing** | `async`/`await` in tests | `AsyncServiceTests`, `OrderServiceTests` |
| **FluentAssertions** | Rich assertion API | `FluentAssertionsTests` |
| **Test Fixtures** | Constructor setup, `IDisposable` teardown | `TestFixtureTests` |
| **Test Attributes** | `[Trait]`, `[Skip]` | `TestAttributesTests` |
| **Static Methods** | Testing static helpers | `StringHelperTests` |
| **Concrete Implementation** | In-memory repository testing | `UserRepositoryTests` |

---

## Project Structure

```
UnitTestingPOC/
├── src/
│   └── UnitTestingPOC/              # Class library (code under test)
│       ├── Calculator.cs
│       ├── StringHelper.cs
│       ├── Validator.cs
│       ├── PriceCalculator.cs
│       ├── AsyncService.cs
│       ├── OrderService.cs
│       ├── UserRepository.cs
│       ├── IRepository.cs
│       ├── IEmailService.cs
│       └── Models/
└── tests/
    └── UnitTestingPOC.Tests/        # Unit test project
        ├── CalculatorTests.cs
        ├── StringHelperTests.cs
        ├── ValidatorTests.cs
        ├── PriceCalculatorTests.cs
        ├── OrderServiceTests.cs
        ├── AsyncServiceTests.cs
        ├── FluentAssertionsTests.cs
        ├── TestFixtureTests.cs
        ├── UserRepositoryTests.cs
        ├── MockingAdvancedTests.cs
        └── TestAttributesTests.cs
```

---

## Getting Started

### Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later

### Clone & Restore

```bash
git clone https://github.com/YOUR_USERNAME/UnitTestingPOC.git
cd UnitTestingPOC
dotnet restore
```

---

## Running Tests

```bash
# Build the solution
dotnet build

# Run all tests
dotnet test

# Run with verbose output
dotnet test --verbosity normal

# Run with code coverage (requires coverlet)
dotnet test --collect:"XPlat Code Coverage"

# Run only tests with specific trait
dotnet test --filter "Category=Fast"
```

---

## Key Packages

| Package | Purpose |
|---------|---------|
| **xUnit** | Test framework |
| **Moq** | Mocking library for dependencies |
| **FluentAssertions** | Expressive, readable assertions |
| **coverlet.collector** | Code coverage collection |

---

## Best Practices

### Test Naming Convention

```
MethodName_Scenario_ExpectedBehavior
```

Example: `Add_WhenGivenTwoNumbers_ReturnsSum`

### Arrange-Act-Assert (AAA) Pattern

```csharp
[Fact]
public void Add_WhenGivenTwoNumbers_ReturnsSum()
{
    // Arrange
    var calculator = new Calculator();
    var a = 5;
    var b = 3;

    // Act
    var result = calculator.Add(a, b);

    // Assert
    result.Should().Be(8);
}
```

---

## License

This project is open source and available under the [MIT License](LICENSE).

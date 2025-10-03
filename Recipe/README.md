# Recipes
Uses .NET9 controllers pattern


## TODO
* Validation
  * DTO validation attributes - done
  * fluentvalidation? maybe nice to add for learning

Validation Strategy Summary

For Learning/Small Projects:
    DTOs (API Layer) → Validation Attributes
    Entities (Data Layer) → No validation, just structure

For Enterprise/Complex Projects:
    DTOs → FluentValidation with shared rules
    Entities → Database constraints only
    Service Layer → Business rule validation

https://learn.microsoft.com/en-us/aspnet/core/mvc/models/validation?view=aspnetcore-9.0
https://docs.fluentvalidation.net/en/latest/


* Real DB
* Tests?
* swaggerdocs - waht is openapi in program.cs?
* logging?
* error handling
* smarter PUT update approach
  * check existing vs new id's
  * remove no longer exist
  * update or add the rest
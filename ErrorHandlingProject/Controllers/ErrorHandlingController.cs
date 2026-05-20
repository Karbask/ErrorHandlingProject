using Microsoft.AspNetCore.Mvc;
using System;

[Route("api/[controller]")]
[ApiController]
public class ErrorHandlingController : ControllerBase
{
    [HttpGet("division")]
    public IActionResult GetDivisionResult(int numerator, int denominator)
    {
        try
        {
            var result = numerator / denominator; // Intentar realizar una división (puede lanzar DivideByZeroException)
            return Ok($"Result: {result}"); // Devolver el resultado si no ocurre una excepción
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}"); // Imprimir la excepción en la consola
            return BadRequest("Cannot divide by zero."); // Devolver un mensaje de error al cliente señalando que no se puede dividir por cero
        }
    }
}

using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc; // Для ControllerBase

namespace Web.Api.Controllers
{
    [Route("api/[controller]")] // Базовый роут: /api/calculator
    [ApiController] // Указывает, что это API контроллер
    public class CalculatorController : ControllerBase
    {
        private readonly ICalculationService _service;

        // Инъекция зависимости сервиса
        public CalculatorController(ICalculationService service)
        {
            _service = service;
        }

        [HttpPost] // POST /api/calculator
        public IActionResult Create(CreateCalculationDto dto)
        {
            var calculation = _service.Create(dto);
            // Возвращаем CreatedAtAction, чтобы указать путь к созданному ресурсу
            return CreatedAtAction(nameof(GetById), new { id = calculation.Id }, calculation);
        }

        [HttpGet] // GET /api/calculator/list
        public IActionResult GetAll()
        {
            var calculations = _service.GetAll();
            return Ok(calculations); // Просто возвращаем список
        }

        // GET /api/calculator/{id}
        [HttpGet("{id:int}")] // {id:int} - ожидаем число в роуте
        public IActionResult GetById(int id)
        {
            var calculation = _service.GetById(id);
            if (calculation == null)
            {
                return NotFound(); // Если не нашли, возвращаем 404
            }
            return Ok(calculation);
        }
    }
}


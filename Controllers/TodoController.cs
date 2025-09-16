using Microsoft.AspNetCore.Mvc;


using TodoApi.Models;


using TodoApi.Services;



namespace TodoApi.Controllers;



[ApiController]


[Route("[controller]")]


public class TodoController : ControllerBase


{


    private readonly TodoService _service;



    public TodoController(TodoService service)


    {


        _service = service;


    }



    [HttpGet]


    public ActionResult<IEnumerable<TodoItem>> GetAll() => Ok(_service.GetAll());



    [HttpGet("{id}")]


    public ActionResult<TodoItem> GetById(long id)


    {


        var todo = _service.GetById(id);


        if (todo is null) return NotFound();


        return Ok(todo);


    }



    [HttpPost]


    public IActionResult Create(TodoItem newTodo)


    {


        var todo = _service.Create(newTodo);


        return CreatedAtAction(nameof(GetById), new { id = todo.Id }, todo);


    }



    [HttpPut("{id}")]


    public IActionResult Update(long id, TodoItem todo)


    {


        if (id != todo.Id) return BadRequest();


        if (_service.GetById(id) is null) return NotFound();


        _service.Update(todo);


        return NoContent();


    }



    [HttpDelete("{id}")]


    public IActionResult Delete(long id)


    {


        if (_service.GetById(id) is null) return NotFound();


        _service.DeleteById(id);


        return NoContent();


    }


}

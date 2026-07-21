using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using TasksCreation.Application.DTOs;
using TasksCreation.Application.Services;
using TasksCreation.Domain.Entities;
using TaskEntity = TasksCreation.Domain.Entities.Task;

namespace TasksCreation.Presentation.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TasksController : ControllerBase
    {

        private readonly TaskService taskService;
        private readonly SubTaskService subTaskService;

        public TasksController(
            TaskService taskService,
            SubTaskService subTaskService)
        {
            this.taskService = taskService;
            this.subTaskService = subTaskService;
        }
        [HttpGet("{id}")]
        public ActionResult<TaskEntity> GetById([FromRoute] int id)
        {
            TaskEntity? task = taskService.GetTaskById(id);

            if (task == null)
                return NotFound();

            return Ok(task);
        }

        [HttpGet]
        public ActionResult<List<TaskEntity>> GetTasks()
        {
            return Ok(taskService.GetTasks());
        }

        [HttpGet("{id}/subtasks/{subid}")]
        public ActionResult<SubTask> GetSubtask(int id, int subid)
        {
            TaskEntity? task = taskService.GetTaskById(id);
            if (task == null)
                return NotFound();

            SubTask? subtask = subTaskService.GetSubTaskById(task, subid);
            if (subtask == null)
                return NotFound();

            return Ok(subtask);
        }

        [HttpPost]
        public async Task<ActionResult<TaskEntity>> Post([FromBody] CreateTaskRequest request)
        {
            TaskEntity task =  taskService.CreateTask(request);

            return CreatedAtAction(
                nameof(GetById),
                new { id = task.Id },
                task
            );
        }

        [HttpPost("{id}/subtasks")]
        public async Task<ActionResult<TaskEntity>> PostSubtask(
            int id, 
            [FromBody] CreateTaskRequest request,
            [FromServices] IValidator<CreateTaskRequest> validator
            )
        {
            ValidationResult validateResut = await validator.ValidateAsync(request);
            if (!validateResut.IsValid)
                return BadRequest(validateResut.Errors);

            TaskEntity? task = taskService.GetTaskById(id);
            if (task == null)
                return NotFound();

            int subtaskId = task.SubTasks.Count;
            Domain.Entities.SubTask subtask = subTaskService.CreateSubTask(request.Title, request.Description, task);

            return Created($"/Tasks/{id}/subtasks/{subtaskId}", subtask);
        }

        [HttpPatch("{id}/subtask/{subid}/complete")]
        public ActionResult<string> CompleteSubtask(int id, int subid)
        {
            TaskEntity? task = taskService.GetTaskById(id);
            if (task == null)
                return NotFound();

            Domain.Entities.SubTask? subtask = subTaskService.GetSubTaskById(task, subid);
            if (subtask == null)
                return NotFound();

            string result = subTaskService.CompleteSubTask(subtask);
            return Ok(result);
        }

        public ActionResult<string> UncompleteSubtask(int id, int subid)
        {
            TaskEntity? task = taskService.GetTaskById(id);
            if (task == null)
                return NotFound();
            SubTask? subtask = subTaskService.GetSubTaskById(task, subid);
            if (subtask == null)
                return NotFound();
            string result = subTaskService.UncompleteSubTask(subtask);
            return Ok(result);
        }

        [HttpPatch("{id}/complete")]
        public ActionResult<string> CompleteTask(int id)
        {
            {
                TaskEntity? task = taskService.GetTaskById(id);
                if (task == null)
                    return NotFound();
                string result = taskService.CompleteTask(task);
                return Ok(result);
            }
        }
        public ActionResult<string> UncompleteTask(int id)
        {
            TaskEntity? task = taskService.GetTaskById(id);
            if (task == null)
                return NotFound();
            string result = taskService.UncompleteTask(task);
            return Ok(result);
        }
    }
}
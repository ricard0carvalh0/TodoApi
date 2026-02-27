using Microsoft.AspNetCore.Mvc;
using TodoApi.Model;

namespace TodoApi.Controllers
{
    [ApiController]
    [Route("tasks")]
    public class TasksController : ControllerBase
    {
        //Banco fake, sendo apenas em memória. Simula um banco real apenas para fins didáticos 
        private static readonly List<TaskItem> _tasks = new()
        {
            new TaskItem { Id = 1, Title = "Aprender Controllers", IsDone = false },
            new TaskItem { Id = 2, Title = "Testando no Swagger", IsDone=false }
        };

        [HttpGet] //-> é um atributo (annotation) que diz ao framework que esse método atende requisições HTTP do tipo get
        public ActionResult<List<TaskItem>> GetAll() => Ok(_tasks); //-> ActionResult significar que esse método pode retornar uma lista de task itens ou um resultado HTTP
                                                                    //ex: NotFound(), BadRequest(), Unauthorized()

    }
}

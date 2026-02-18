using Todolist.Domain.Entities;

namespace Todolist.Application.DTOs
{
    public class TodoTaskDto
    {
        public TodoTaskDto()
        {            
        }

        public TodoTaskDto(TodoTask entity)
        {
            
            Id = entity.Id;
            Name = entity.Name;
            Description = entity.Description;
            StartDate = entity.StartDate;
            EndDate = entity.EndDate;
            Status = entity.Status;
            TotalEffortRequired = entity.TotalEffortRequired;

        }

        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string Status { get; set; }
        public decimal TotalEffortRequired { get; set; }


    }
}

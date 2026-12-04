using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;

namespace RevisionFinDeSession.Models
{
    public class Project
    {
        public int Id { get; set; }
        [DisplayName("Name")]
        public string Name { get; set; } = string.Empty;

        public List<MyTask>? Tasks { get; set; }
    }
}

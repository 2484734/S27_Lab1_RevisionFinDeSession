using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RevisionFinDeSession.Models
{
    public class MyTask
    {
        public int Id { get; set; }
        public int ProjetId { get; set; }

        [ForeignKey("ProjetId")]
        public Project? Projet { get; set; }

        [StringLength(64, MinimumLength = 4, ErrorMessage = "ErrorMessageName")]
        [Required(ErrorMessage = "ErrorMessageNameRequired")]
        public string Name { get; set; }
        [StringLength(1024, MinimumLength = 10, ErrorMessage = "ErrorMessageComments")]
        [Required(ErrorMessage = "ErrorMessageCommentsRequired")]
        public string Comments { get; set; }
        public DateTime? CompletionDate { get; set; }

    }
}

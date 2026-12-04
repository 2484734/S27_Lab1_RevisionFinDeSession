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

        [StringLength(64, MinimumLength = 4, ErrorMessage = "Le nom doit contenir entre {2}-{1} caractères.")]
        public string Name { get; set; }
        [StringLength(1024, MinimumLength = 10, ErrorMessage = "Un commentaire doit faire entre {2}-{1} caractères.")]
        public string Comments { get; set; }
        public DateTime? CompletionDate { get; set; }

    }
}

using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace OneToOneAPIDemo.Models
{
    public class Passport
    {
        [Key, ForeignKey("Person")]
        public int PersonId { get; set; }

        public string PassportNumber { get; set; }

        public DateTime IssueDate { get; set; }

        public DateTime ExpiryDate { get; set; }

        // Do not serialize or expect this during model-binding to avoid cycles
        [JsonIgnore]
        [ValidateNever]   // optional; it's fine to keep ValidateNever
        public Person Person { get; set; }
    }
}

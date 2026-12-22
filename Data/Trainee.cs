using System;

using System.ComponentModel.DataAnnotations;

namespace FlashaApiDemo.Data
{
    public class Trainee
    {
        [Key]
        public int TraineeId { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
        [EmailAddress]
        public string Email { get; set; }

    }
}
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Football_Betting.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Username { get; set; } 

        [Required]
        [MaxLength(100)]
        public string Password { get; set; }

        [Required]
        [MaxLength(100)]
        public string Email { get; set; } 

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } 

        [Required]
        public decimal Balance { get; set; } 

        public ICollection<Bet> Bets { get; set; }
            = new List<Bet>();
    }
}

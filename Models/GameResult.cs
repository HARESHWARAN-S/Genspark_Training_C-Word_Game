using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WordGame.Models
{
public class GuessResult
{
    public string Guess { get; set; }
    public string Feedback { get; set; } // G/Y/X
    public bool IsCorrect { get; set; }
}
}
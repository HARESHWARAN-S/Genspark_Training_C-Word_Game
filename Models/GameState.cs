using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WordGame.Models
{
public class GameState
{
    public string SecretWord { get; set; }
    public int AttemptsLeft { get; set; }
    public List<string> PreviousGuesses { get; set; } = new();
}
}
using System.Collections.Generic;

namespace GuessNumber;

public interface IDifficultyProvider
{
    List<Settings> GetAll();
}

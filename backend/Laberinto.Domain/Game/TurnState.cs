namespace Laberinto.Domain.Game;

public sealed class TurnState
{
    private readonly List<Guid> _playerOrder;
    private int _currentPlayerIndex;

    public TurnPhase CurrentPhase { get; private set; }

    public TurnState(IEnumerable<Guid> playerOrder)
    {
        ArgumentNullException.ThrowIfNull(playerOrder);

        var configuredOrder = playerOrder.ToArray();
        if (configuredOrder.Length is < 2 or > 4)
        {
            throw new ArgumentOutOfRangeException(
                nameof(playerOrder),
                "A game requires between two and four players.");
        }

        if (configuredOrder.Any(playerId => playerId == Guid.Empty) ||
            configuredOrder.Distinct().Count() != configuredOrder.Length)
        {
            throw new ArgumentException(
                "Player order must contain unique, non-empty identifiers.",
                nameof(playerOrder));
        }

        _playerOrder = configuredOrder.ToList();
        _currentPlayerIndex = 0;
        CurrentPhase = TurnPhase.WaitingForRoll;
    }

    public Guid CurrentPlayerId => _playerOrder[_currentPlayerIndex];

    public bool IsPlayerTurn(Guid playerId)
    {
        return CurrentPlayerId == playerId;
    }

    public void AdvancePhase(TurnPhase newPhase)
    {
        if (!Enum.IsDefined(newPhase))
        {
            throw new ArgumentOutOfRangeException(nameof(newPhase));
        }

        CurrentPhase = newPhase;
    }

    public void NextTurn()
    {
        _currentPlayerIndex = (_currentPlayerIndex + 1) % _playerOrder.Count;
        CurrentPhase = TurnPhase.WaitingForRoll;
    }

    public bool RemovePlayer(Guid playerId)
    {
        var index = _playerOrder.IndexOf(playerId);
        if (index < 0)
        {
            return false;
        }

        var wasCurrentPlayer = index == _currentPlayerIndex;
        _playerOrder.RemoveAt(index);

        if (_playerOrder.Count == 0)
        {
            _currentPlayerIndex = 0;
            return wasCurrentPlayer;
        }

        if (index < _currentPlayerIndex)
        {
            _currentPlayerIndex--;
        }

        _currentPlayerIndex %= _playerOrder.Count;

        if (wasCurrentPlayer)
        {
            CurrentPhase = TurnPhase.WaitingForRoll;
        }

        return wasCurrentPlayer;
    }
}

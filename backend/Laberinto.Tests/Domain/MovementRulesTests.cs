using Laberinto.Domain.Board;
using Laberinto.Domain.Game;
using Laberinto.Domain.Rules;

namespace Laberinto.Tests.Domain;

public class MovementRulesTests
{
    [Fact]
    public void Path_moves_through_open_adjacent_positions()
    {
        var board = new BoardDefinition([]);

        var result = MovementRules.ExecutePath(
            board,
            new Position(0, 0),
            new Position(0, 0),
            new HashSet<Position>(),
            [Direction.Right, Direction.Down],
            out var finalPosition);

        Assert.Equal(MoveResult.Success, result);
        Assert.Equal(new Position(1, 1), finalPosition);
    }

    [Fact]
    public void Wall_collision_returns_the_player_to_the_starting_corner()
    {
        var board = new BoardDefinition(
            [new Wall(new Position(0, 0), new Position(0, 1))]);
        var startingCorner = new Position(5, 5);

        var result = MovementRules.ExecutePath(
            board,
            new Position(0, 0),
            startingCorner,
            new HashSet<Position>(),
            [Direction.Right],
            out var finalPosition);

        Assert.Equal(MoveResult.BlockedByWall, result);
        Assert.Equal(startingCorner, finalPosition);
    }

    [Fact]
    public void Path_cannot_return_to_a_position_visited_during_the_turn()
    {
        var board = new BoardDefinition([]);

        Assert.Throws<InvalidMoveException>(() => MovementRules.ExecutePath(
            board,
            new Position(0, 0),
            new Position(0, 0),
            new HashSet<Position>(),
            [Direction.Right, Direction.Left],
            out _));
    }

    [Fact]
    public void Path_cannot_leave_the_board()
    {
        var board = new BoardDefinition([]);

        Assert.Throws<InvalidMoveException>(() => MovementRules.ExecutePath(
            board,
            new Position(0, 0),
            new Position(0, 0),
            new HashSet<Position>(),
            [Direction.Up],
            out _));
    }

    [Fact]
    public void A_player_cannot_backtrack_across_separate_move_calls_within_the_same_turn()
    {
        var board = new BoardDefinition([]);
        var player = new Player(Guid.NewGuid(), "Ana", PlayerColor.Red, new Position(0, 0));

        var firstStepResult = MovementRules.ExecutePath(
            board,
            player.Position,
            player.StartingPosition,
            player.VisitedThisTurn,
            [Direction.Right],
            out var afterFirstStep);
        player.MoveTo(afterFirstStep);

        Assert.Equal(MoveResult.Success, firstStepResult);
        Assert.Equal(new Position(0, 1), player.Position);

        Assert.Throws<InvalidMoveException>(() => MovementRules.ExecutePath(
            board,
            player.Position,
            player.StartingPosition,
            player.VisitedThisTurn,
            [Direction.Left],
            out _));
    }

    [Fact]
    public void A_new_turn_resets_the_players_visited_cells_allowing_a_previous_path_to_be_walked_again()
    {
        var board = new BoardDefinition([]);
        var player = new Player(Guid.NewGuid(), "Ana", PlayerColor.Red, new Position(0, 0));

        var firstStepResult = MovementRules.ExecutePath(
            board,
            player.Position,
            player.StartingPosition,
            player.VisitedThisTurn,
            [Direction.Right],
            out var afterFirstStep);
        player.MoveTo(afterFirstStep);
        Assert.Equal(MoveResult.Success, firstStepResult);

        player.BeginTurn();

        var secondStepResult = MovementRules.ExecutePath(
            board,
            player.Position,
            player.StartingPosition,
            player.VisitedThisTurn,
            [Direction.Left],
            out var afterSecondStep);
        player.MoveTo(afterSecondStep);

        Assert.Equal(MoveResult.Success, secondStepResult);
        Assert.Equal(new Position(0, 0), player.Position);
    }
}

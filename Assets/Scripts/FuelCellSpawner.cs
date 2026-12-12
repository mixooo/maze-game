using UnityEngine;

/// <summary>
/// Puts the fuel cell at a random spot every round, as in Milestone 1.
/// Every spot is at least half of the full route away from the start, and
/// the same spot is never used twice in a row.
/// Runs in Awake so TargetAnimation.Start() sees the new position.
/// </summary>
public class FuelCellSpawner : MonoBehaviour
{
    [Tooltip("The target. Empty = the object with a GoalTrigger.")]
    [SerializeField] Transform fuelCell;
    [Tooltip("Possible positions on the maze floor (X, Z).")]
    [SerializeField] Vector2[] spots =
    {
        new Vector2(0, 2), new Vector2(-10, 2),
        new Vector2(2, 6), new Vector2(10, 6),
        new Vector2(0, 10), new Vector2(-10, 10)
    };

    // Static, so it survives the scene reload that Restart does.
    static int lastSpot = -1;

    void Awake()
    {
        if (fuelCell == null)
        {
            GoalTrigger goal = FindFirstObjectByType<GoalTrigger>();
            if (goal != null) fuelCell = goal.transform;
        }
        if (fuelCell == null || spots.Length == 0) return;

        int spot = Random.Range(0, spots.Length);
        if (spot == lastSpot) spot = (spot + Random.Range(1, spots.Length)) % spots.Length;
        lastSpot = spot;

        fuelCell.position = new Vector3(spots[spot].x, fuelCell.position.y, spots[spot].y);
    }
}

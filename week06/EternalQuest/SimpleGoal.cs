

public class SimpleGoal : Goal
{
    private bool _isComplete;

    public SimpleGoal(string shortname, string description, int points) : base(shortname, description, points)
    {
        _isComplete = false;
    }

    public override int RecordEvent()
    {
        if (!_isComplete)
        {
            _isComplete = true;
            return _points;
        }
        return 0;
    }

    public override bool IsComplete()
    {
        return _isComplete;
    }

    public override string GetStringRepresentation()
    {
        return $"SimpleGoal|{_shortname}|{_description}|{_points}|{_isComplete}";
    }
}
// Exceeding Requirements:
// Added a gamification leveling and ranking system in GoalManager.
// Every 500 points, the player levels up and unlocks a new rank (Novice, Apprentice, Adventurer, Champion, Eternal Legend),
// with a visual progress bar in DisplayPlayerInfo() and a Level Up notification in RecordEvent().



using System;

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}
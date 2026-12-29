using System;
using System.Collections.Generic;
using System.Text;

namespace Command
{
    public class RobotController
    {
        private readonly List<ICommand> _commands = new();  
        private readonly Stack<ICommand> _history = new();  
        public void AddCommand(ICommand command)
        {
            _commands.Add(command);
        }

        public void UndoLast()
        {
            if (_history.Count > 0)
            {
                var command = _history.Pop();
                command.Undo();
            }
        }

        public void RunAllCommands()
        {
            foreach (var command in _commands)
            {
                command.Execute();
                _history.Push(command);
            }
            _commands.Clear(); //  All executed
        }
    }
}

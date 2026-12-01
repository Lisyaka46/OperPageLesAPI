using Interpreter.Commands;
using Interpreter.Commands.Base;
using Interpreter.Enums;
using Interpreter.Interfaices;
using Interpreter.Interpreters;
using InterpreterCommand.Classes;
using InterpreterCommand.Interfaices;
using System.CodeDom.Compiler;
using System.Windows.Input;

namespace OPLAPI.CORE.Interpreter
{
    /// <summary>
    /// Класс управления интерпретатором
    /// </summary>
    public static class IC
    {
        /// <summary>
        /// Объект исключения указывающий на отсутствие доступа по текущему индексу к интерпретатору
        /// </summary>
        private static readonly InvalidOperationException InvalidIDExecutor =
            new("Невозможно получить, по неизвестному индексу, интерпретатор");

        /// <summary>
        /// Доступные интерпретаторы
        /// </summary>
        private static readonly Dictionary<int, COMInterpreter<ICommandViewer>> Interpreters;

        static IC()
        {
            Interpreters = [];
        }

        /// <summary>
        /// Активировать команду
        /// </summary>
        /// <param name="IDExecutor">Индексный код исполнителя команды</param>
        /// <param name="CommandView">Визуализатор команды</param>
        /// <param name="CommandString">Строка команды</param>
        /// <exception cref="InvalidOperationException"/>
        public static async Task<CommandStateResult> ActivateActionCommand(int IDExecutor, string CommandString,
            ICommandViewer? CommandView = default)
        {
            if (CommandString.Length == 0) return CommandStateResult.Failed(string.Empty, string.Empty);
            if (!Interpreters.TryGetValue(IDExecutor, out COMInterpreter<ICommandViewer>? Executor)) throw InvalidIDExecutor;
            ICommand<ICommandViewer>? Command = Executor.SearchCommand(CommandString);
            string[] Parameters = COMInterpreterBase.ReadParametersCommand(CommandString);
            if (Command == null)
            {
                string Name = COMInterpreterBase.ReadNameCommand(CommandString);
                return CommandStateResult.FaledCommand(Name);
            }
            else return await Command.ExecuteCommand(Parameters, CommandView);
        }

        /// <summary>
        /// Инициализировать новый пустой интерпретатор команд
        /// </summary>
        /// <param name="IDExecutor">Ключ интерпретатора</param>
        public static void InicializeInperpreter(out int IDExecutor)
        {
            COMInterpreter<ICommandViewer> interpreter = new();
            do
            {
                IDExecutor = Random.Shared.Next();
            } while(!Interpreters.TryAdd(IDExecutor, interpreter));
        }

        ///// <summary>
        ///// Добавить новую команду интерпретатору
        ///// </summary>
        ///// <param name="IDExecutor">Ключ интерпретатора</param>
        //public static void AppendCommand(int IDExecutor)
        //{
        //    if (Interpreters.TryGetValue(IDExecutor, out COMInterpreter<ICommandViewer>? Executor))
        //    {
        //        Executor.AddCommand()
        //        return;
        //    }
        //    throw InvalidIDExecutor;
        //}
    }
}

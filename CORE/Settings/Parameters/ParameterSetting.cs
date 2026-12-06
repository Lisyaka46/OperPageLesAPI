using OPLAPI.CORE.Settings.Base;

namespace OPLAPI.CORE.Settings.Parameters
{
    /// <summary>
    /// Класс обычного параметра для категории настроек
    /// </summary>
    /// <typeparam name="TValue">Хранимый тип для настроек</typeparam>
    public class ParameterSetting<TValue> : ParameterSettingBase
    {
        /// <summary>
        /// Значение параметра по умолчанию зависимого типа
        /// </summary>
        public new TValue DefaultValue => (TValue)base.DefaultValue;

        /// <summary>
        /// Значение параметра настроек зависимого типа
        /// </summary>
        public new TValue Value
        {
            get => (TValue)base.Value;
            set
            {
                if (value is null)
                    throw new ArgumentNullException(nameof(value));
                base.Value = value;
            }
        }

        /// <summary>
        /// Инициализировать параметр настроек
        /// </summary>
        /// <param name="SourceDefaultValue">Значение по умолчанию</param>
        /// <exception cref="ArgumentNullException">Исключение при нулевом передаваемом значении</exception>
        public ParameterSetting(TValue SourceDefaultValue) : base(SourceDefaultValue ?? throw new ArgumentNullException(nameof(SourceDefaultValue)))
        {

        }

        /// <summary>
        /// Инициализировать параметр настроек с текущим значением
        /// </summary>
        /// <param name="SourceDefaultValue">Значение по умолчанию</param>
        /// <param name="SourceValue">Присваемое текущее значение</param>
        /// <exception cref="ArgumentNullException">Исключение при нулевом передаваемом значении</exception>
        public ParameterSetting(TValue SourceDefaultValue, TValue SourceValue) : 
            base(SourceDefaultValue ?? throw new ArgumentNullException(nameof(SourceDefaultValue)),
                 SourceValue ?? throw new ArgumentNullException(nameof(SourceValue)))
        {

        }

        /// <summary>
        /// Неявное преобразование хранимого типа данных в объект параметра
        /// </summary>
        /// <param name="value">Преобразовываемое значение</param>
        public static implicit operator ParameterSetting<TValue>(TValue value) => new(value);

        /// <summary>
        /// Неявное преобразование объекта параметра настроек в хранимый тип
        /// </summary>
        /// <param name="obj">Объект настроек</param>
        public static implicit operator TValue(ParameterSetting<TValue> obj) => obj.Value;
    }
}

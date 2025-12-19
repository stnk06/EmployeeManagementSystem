using System.ComponentModel;
using System.Runtime.CompilerServices; // For [CallerMemberName]
using System.Collections.Generic; // For EqualityComparer

namespace EmployeeManagementSystem.ViewModels
{
    /// <summary>
    /// Base class for all ViewModels, implementing INotifyPropertyChanged.
    /// This allows the View to automatically update when ViewModel properties change.
    /// </summary>
    public abstract class BaseViewModel : INotifyPropertyChanged
    {
        /// <summary>
        /// Event that is raised when a property value changes.
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Method to invoke the PropertyChanged event, notifying the View of a property change.
        /// </summary>
        /// <param name="propertyName">The name of the changed property. Automatically determined by the compiler.</param>
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// Sets the value of a property and calls OnPropertyChanged if the value has changed.
        /// </summary>
        /// <typeparam name="T">The type of the property.</typeparam>
        /// <param name="field">A reference to the field storing the property value.</param>
        /// <param name="value">The new value of the property.</param>
        /// <param name="propertyName">The name of the property. Automatically determined by the compiler.</param>
        /// <returns>True if the property value changed; otherwise, false.</returns>
        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value)) return false; // If the value hasn't changed, exit
            field = value; // Set the new value
            OnPropertyChanged(propertyName); // Notify of the change
            return true;
        }

        private string _errorMessage;
        /// <summary>
        /// Сообщение об ошибке, которое может быть отображено в UI.
        /// </summary>
        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }
    }
}

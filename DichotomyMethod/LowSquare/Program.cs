using LeastSquaresApp;
using System;
using System.Windows.Forms;

namespace LowSquare {
  internal static class Program {
    [STAThread]
    static void Main() {
      Application.EnableVisualStyles();
      Application.SetCompatibleTextRenderingDefault(false);
      // Запускаем нашу форму. 
      // Если ваша форма называется Square, напишите new Square()
      // Если theLeastSquaresMethod, напишите new theLeastSquaresMethod()
      Application.Run(new theLeastSquaresMethod());
    }
  }
}
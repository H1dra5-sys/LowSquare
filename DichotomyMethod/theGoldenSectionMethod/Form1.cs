using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace theGoldenSectionMethod {
  public partial class GoldenSection : Form {
    public GoldenSection() {
      InitializeComponent();
    }

    double a, b, originalA, originalB, eArg, x, y, step;

    private void очиститьToolStripMenuItem_Click(object sender, EventArgs e) {
      aBox.Clear();
      bBox.Clear();
      eArgBox.Clear();
      stepBox.Clear();
      Answer.Text = "";
      Maximum.Text = "";
      Root.Text = "";
      functionBox.Clear();
      functionGraph.Series[0].Points.Clear();
    }

    string formulaReplace, formula;
    int iterations, maxIterations;
    NCalc.Expression expression;
    bool divisionByZero;

    private void рассчитатьToolStripMenuItem_Click(object sender, EventArgs e) {
      Answer.Text = "";
      Maximum.Text = "";
      Root.Text = "";
      maxIterations = 1000;
      iterations = 0;

      if (!double.TryParse(aBox.Text, out a) || !double.TryParse(bBox.Text, out b) ||
          !double.TryParse(eArgBox.Text, out eArg) || !double.TryParse(stepBox.Text, out step)) {
        MessageBox.Show("Введите корректные числа");
        return;
      }

      if (eArg < 0 || eArg > 15 || eArg % 1 != 0) {
        MessageBox.Show("Количество знаков после запятой должно быть целым числом от 0 до 15");
        return;
      }
      double actualPrecision = Math.Pow(10, -eArg);

      if (a >= b) {
        MessageBox.Show("Значение a должно быть меньше b");
        return;
      }

      originalA = a;
      originalB = b;

      functionGraph.Series[0].Points.Clear();
      functionGraph.ChartAreas[0].AxisX.Minimum = a;
      functionGraph.ChartAreas[0].AxisX.Maximum = b;
      functionGraph.ChartAreas[0].AxisY.Minimum = -25;
      functionGraph.ChartAreas[0].AxisY.Maximum = 25;
      functionGraph.ChartAreas[0].AxisY.Interval = 5;

      formula = functionBox.Text;
      formulaReplace = formula.Replace("x", "[x]");
      expression = new NCalc.Expression(formulaReplace);

      try {
        expression.Parameters["x"] = a;
        double testA = Convert.ToDouble(expression.Evaluate());
        expression.Parameters["x"] = b;
        double testB = Convert.ToDouble(expression.Evaluate());

        if (double.IsNaN(testA) || double.IsInfinity(testA) || double.IsNaN(testB) || double.IsInfinity(testB)) {
          MessageBox.Show("Функция не определена на концах отрезка.");
          return;
        }
      } catch (Exception) {
        MessageBox.Show("Ошибка в формуле функции. Проверьте синтаксис (например, Sin(x)).");
        return;
      }

      expression.Parameters["x"] = a; double fA = Convert.ToDouble(expression.Evaluate());
      expression.Parameters["x"] = b; double fB = Convert.ToDouble(expression.Evaluate());

      double xMin = 0, yMin = 0;
      bool minFound = false;

      {
        double tau = (Math.Sqrt(5) - 1) / 2;
        double left = originalA, right = originalB;
        double x1 = right - tau * (right - left);
        double x2 = left + tau * (right - left);
        double f1, f2;

        expression.Parameters["x"] = x1; f1 = Convert.ToDouble(expression.Evaluate());
        expression.Parameters["x"] = x2; f2 = Convert.ToDouble(expression.Evaluate());

        iterations = 0;
        while (Math.Abs(right - left) > actualPrecision && iterations < maxIterations) {
          if (f1 < f2) {
            right = x2;
            x2 = x1; f2 = f1;
            x1 = right - tau * (right - left);
            expression.Parameters["x"] = x1; f1 = Convert.ToDouble(expression.Evaluate());
          } else {
            left = x1;
            x1 = x2; f1 = f2;
            x2 = left + tau * (right - left);
            expression.Parameters["x"] = x2; f2 = Convert.ToDouble(expression.Evaluate());
          }
          iterations++;
        }

        xMin = (left + right) / 2;
        expression.Parameters["x"] = xMin;
        yMin = Convert.ToDouble(expression.Evaluate());

        if (xMin > originalA + 0.001 && xMin < originalB - 0.001 &&
            !double.IsNaN(yMin) && !double.IsInfinity(yMin) && Math.Abs(yMin) <= 1000) {
          minFound = true;
        }
      }

      double xMax = 0, yMax = 0;
      bool maxFound = false;

      {
        double tau = (Math.Sqrt(5) - 1) / 2;
        double left = originalA, right = originalB;
        double x1 = right - tau * (right - left);
        double x2 = left + tau * (right - left);
        double f1, f2;

        Func<double, double> negFunc = (val) => {
          expression.Parameters["x"] = val;
          return -Convert.ToDouble(expression.Evaluate());
        };

        f1 = negFunc(x1);
        f2 = negFunc(x2);

        iterations = 0;
        while (Math.Abs(right - left) > actualPrecision && iterations < maxIterations) {
          if (f1 < f2) {
            right = x2;
            x2 = x1; f2 = f1;
            x1 = right - tau * (right - left);
            f1 = negFunc(x1);
          } else {
            left = x1;
            x1 = x2; f1 = f2;
            x2 = left + tau * (right - left);
            f2 = negFunc(x2);
          }
          iterations++;
        }

        xMax = (left + right) / 2;
        expression.Parameters["x"] = xMax;
        yMax = Convert.ToDouble(expression.Evaluate());

        if (xMax > originalA + 0.001 && xMax < originalB - 0.001 &&
            !double.IsNaN(yMax) && !double.IsInfinity(yMax) && Math.Abs(yMax) <= 1000) {
          maxFound = true;
        }
      }

      double xRoot = 0;
      bool rootFound = false;

      if (fA * fB < 0) {
        double left = originalA, right = originalB;
        double mid = 0;
        iterations = 0;
        bool error = false;

        while (Math.Abs(right - left) > actualPrecision && iterations < maxIterations) {
          mid = (left + right) / 2;
          expression.Parameters["x"] = mid;
          try {
            double fMidVal = Convert.ToDouble(expression.Evaluate());
            if (double.IsNaN(fMidVal)) { error = true; break; }

            expression.Parameters["x"] = left;
            double fLeftVal = Convert.ToDouble(expression.Evaluate());

            if (fLeftVal * fMidVal <= 0) {
              right = mid;
            } else {
              left = mid;
            }
          } catch {
            error = true; break;
          }
          iterations++;
        }

        if (!error) {
          xRoot = (left + right) / 2;
          expression.Parameters["x"] = xRoot;
          double yRoot = Convert.ToDouble(expression.Evaluate());
          if (Math.Abs(yRoot) < 0.1) {
            rootFound = true;
          }
        }
      }

      if (minFound) Answer.Text = xMin.ToString("F" + (int)eArg);
      else Answer.Text = "Нет (на границе)";

      if (maxFound) Maximum.Text = xMax.ToString("F" + (int)eArg);
      else Maximum.Text = "Нет (на границе)";

      if (rootFound) Root.Text = xRoot.ToString("F" + (int)eArg);
      else Root.Text = "не найден";

      functionGraph.Series[0].ChartType = SeriesChartType.Line;
      functionGraph.Series[0].EmptyPointStyle.Color = Color.Transparent;
      functionGraph.Series[0].EmptyPointStyle.BorderWidth = 0;

      double prevY = double.NaN;
      divisionByZero = false;

      if (originalB - originalA <= 15) {
        functionGraph.ChartAreas[0].AxisX.Interval = 2;
      } else {
        functionGraph.ChartAreas[0].AxisX.Interval = 5;
      }

      for (x = originalA; x <= originalB; x += step) {
        expression.Parameters["x"] = x;
        try {
          y = Convert.ToDouble(expression.Evaluate());
        } catch {
          var emptyPoint = functionGraph.Series[0].Points.AddXY(x, 0);
          functionGraph.Series[0].Points[functionGraph.Series[0].Points.Count - 1].IsEmpty = true;
          prevY = double.NaN;
          divisionByZero = true;
          continue;
        }

        if (double.IsNaN(y) || double.IsInfinity(y)) {
          var emptyPoint = functionGraph.Series[0].Points.AddXY(x, 0);
          functionGraph.Series[0].Points[functionGraph.Series[0].Points.Count - 1].IsEmpty = true;
          prevY = double.NaN;
          divisionByZero = true;
          continue;
        }

        if (!double.IsNaN(prevY)) {
          if (Math.Abs(y) > 100 || Math.Abs(prevY) > 100 || Math.Sign(y) != Math.Sign(prevY)) {
            var emptyPoint = functionGraph.Series[0].Points.AddXY(x, 0);
            functionGraph.Series[0].Points[functionGraph.Series[0].Points.Count - 1].IsEmpty = true;
          }
        } else if (Math.Abs(y) > 100) {
          var emptyPoint = functionGraph.Series[0].Points.AddXY(x, 0);
          functionGraph.Series[0].Points[functionGraph.Series[0].Points.Count - 1].IsEmpty = true;
        }

        functionGraph.Series[0].Points.AddXY(x, y);
        prevY = y;
      }

      if (divisionByZero) {
        MessageBox.Show("На графике есть разрывы (деление на 0 или недопустимые значения).");
      }

      if (minFound) {
        functionGraph.Series[0].Points.AddXY(xMin, yMin);
        int idx = functionGraph.Series[0].Points.Count - 1;
        functionGraph.Series[0].Points[idx].MarkerStyle = MarkerStyle.Circle;
        functionGraph.Series[0].Points[idx].MarkerSize = 8;
        functionGraph.Series[0].Points[idx].MarkerColor = Color.Red;
      }

      if (maxFound) {
        functionGraph.Series[0].Points.AddXY(xMax, yMax);
        int idx = functionGraph.Series[0].Points.Count - 1;
        functionGraph.Series[0].Points[idx].MarkerStyle = MarkerStyle.Circle;
        functionGraph.Series[0].Points[idx].MarkerSize = 8;
        functionGraph.Series[0].Points[idx].MarkerColor = Color.Green;
      }

      if (rootFound) {
        functionGraph.Series[0].Points.AddXY(xRoot, 0);
        int idx = functionGraph.Series[0].Points.Count - 1;
        functionGraph.Series[0].Points[idx].MarkerStyle = MarkerStyle.Diamond;
        functionGraph.Series[0].Points[idx].MarkerSize = 8;
        functionGraph.Series[0].Points[idx].MarkerColor = Color.Blue;
      }
    }
  }
}
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace LeastSquaresApp {
  public partial class theLeastSquaresMethod : Form {
    public theLeastSquaresMethod() {
      InitializeComponent();
      InitializeDataGridView();
    }

    // Инициализация таблицы
    private void InitializeDataGridView() {
      dataGridView1.Columns.Add("X", "X");
      dataGridView1.Columns.Add("Y", "Y");
      dataGridView1.AllowUserToAddRows = true;
    }

    // Кнопка "Рассчитать"
    private void рассчитатьToolStripMenuItem_Click(object sender, EventArgs e) {
      Answer.Text = "";
      functionGraph.Series.Clear();

      // Сброс масштаба графика
      functionGraph.ChartAreas[0].AxisX.Minimum = double.NaN;
      functionGraph.ChartAreas[0].AxisY.Minimum = double.NaN;

      // 1. Считываем точки из таблицы
      List<double> xList = new List<double>();
      List<double> yList = new List<double>();

      foreach (DataGridViewRow row in dataGridView1.Rows) {
        if (row.IsNewRow) continue; // Пропускаем строку для добавления новых данных

        // Проверка на пустые ячейки (null или пустая строка)
        if (row.Cells[0].Value == null || row.Cells[1].Value == null) continue;
        if (string.IsNullOrWhiteSpace(row.Cells[0].Value.ToString()) ||
            string.IsNullOrWhiteSpace(row.Cells[1].Value.ToString())) continue;

        if (double.TryParse(row.Cells[0].Value.ToString(), out double x) &&
            double.TryParse(row.Cells[1].Value.ToString(), out double y)) {
          xList.Add(x);
          yList.Add(y);
        } else {
          MessageBox.Show($"Ошибка в строке {row.Index + 1}: введены не числа. Проверьте данные.");
          return;
        }
      }

      if (xList.Count < 2) {
        MessageBox.Show("Введите минимум 2 точки для построения прямой (n=1).");
        return;
      }

      // 2. Метод наименьших квадратов (МНК)
      double n = xList.Count;
      double sumX = xList.Sum();
      double sumY = yList.Sum();
      double sumXY = xList.Zip(yList, (x, y) => x * y).Sum();
      double sumX2 = xList.Sum(x => x * x);
      double sumX3 = xList.Sum(x => x * x * x);
      double sumX4 = xList.Sum(x => x * x * x * x);
      double sumX2Y = xList.Zip(yList, (x, y) => x * x * y).Sum();

      // --- n = 1 (Линейная аппроксимация: y = a0 + a1*x) ---
      double det1 = n * sumX2 - sumX * sumX;
      if (Math.Abs(det1) < 1e-10) {
        MessageBox.Show("Точки расположены так, что прямую построить невозможно (все X одинаковые).");
        return;
      }

      double a0_1 = (sumY * sumX2 - sumX * sumXY) / det1;
      double a1_1 = (n * sumXY - sumX * sumY) / det1;

      // --- n = 2 (Квадратичная аппроксимация: y = a0 + a1*x + a2*x^2) ---
      double a0_2 = 0, a1_2 = 0, a2_2 = 0;
      if (n >= 3) {
        double[,] matrix = {
          { n, sumX, sumX2, sumY },
          { sumX, sumX2, sumX3, sumXY },
          { sumX2, sumX3, sumX4, sumX2Y }
        };

        // Решение системы методом Гаусса
        int size = 3;
        for (int i = 0; i < size; i++) {
          int maxRow = i;
          for (int k = i + 1; k < size; k++) {
            if (Math.Abs(matrix[k, i]) > Math.Abs(matrix[maxRow, i])) maxRow = k;
          }
          for (int k = i; k <= size; k++) {
            double tmp = matrix[maxRow, k];
            matrix[maxRow, k] = matrix[i, k];
            matrix[i, k] = tmp;
          }
          for (int k = i + 1; k < size; k++) {
            double factor = matrix[k, i] / matrix[i, i];
            for (int j = i; j <= size; j++) {
              matrix[k, j] -= factor * matrix[i, j];
            }
          }
        }

        double[] res = new double[size];
        for (int i = size - 1; i >= 0; i--) {
          double sum = 0;
          for (int j = i + 1; j < size; j++) {
            sum += matrix[i, j] * res[j];
          }
          res[i] = (matrix[i, size] - sum) / matrix[i, i];
        }
        a0_2 = res[0];
        a1_2 = res[1];
        a2_2 = res[2];
      } else {
        MessageBox.Show("Для квадратичной аппроксимации (n=2) нужно минимум 3 точки.");
      }

      // 3. Вывод результатов
      string result = $"n=1 (Линейная): y = {a1_1:F4}x + {a0_1:F4}\n";
      if (n >= 3) {
        result += $"n=2 (Квадратичная): y = {a2_2:F4}x^2 + {a1_2:F4}x + {a0_2:F4}";
      }
      Answer.Text = result;

      // 4. Построение графика
      functionGraph.Series.Add("Исходные точки");
      functionGraph.Series["Исходные точки"].ChartType = SeriesChartType.Point;
      functionGraph.Series["Исходные точки"].MarkerSize = 8;
      functionGraph.Series["Исходные точки"].MarkerColor = Color.Red;

      functionGraph.Series.Add("n=1 (Прямая)");
      functionGraph.Series["n=1 (Прямая)"].ChartType = SeriesChartType.Line;
      functionGraph.Series["n=1 (Прямая)"].BorderWidth = 2;

      if (n >= 3) {
        functionGraph.Series.Add("n=2 (Парабола)");
        functionGraph.Series["n=2 (Парабола)"].ChartType = SeriesChartType.Line;
        functionGraph.Series["n=2 (Парабола)"].BorderWidth = 2;
        functionGraph.Series["n=2 (Парабола)"].BorderDashStyle = ChartDashStyle.Dash;
      }

      double minX = xList.Min();
      double maxX = xList.Max();
      double step = (maxX - minX) / 100;
      if (step == 0) step = 1;

      foreach (var pair in xList.Zip(yList, (x, y) => new { x, y })) {
        functionGraph.Series["Исходные точки"].Points.AddXY(pair.x, pair.y);
      }

      for (double x = minX; x <= maxX; x += step) {
        double y1 = a1_1 * x + a0_1;
        functionGraph.Series["n=1 (Прямая)"].Points.AddXY(x, y1);

        if (n >= 3) {
          double y2 = a2_2 * x * x + a1_2 * x + a0_2;
          functionGraph.Series["n=2 (Парабола)"].Points.AddXY(x, y2);
        }
      }
    }

    // Кнопка "Очистить"
    private void очиститьToolStripMenuItem_Click(object sender, EventArgs e) {
      dataGridView1.Rows.Clear();
      Answer.Text = "";
      functionGraph.Series.Clear();
    }
  }
}
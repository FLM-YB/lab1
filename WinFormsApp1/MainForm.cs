using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using WinFormsApp1.WinFormsApp1;

namespace WinFormsApp1
{
    public partial class MainForm : Form
    {
        private Shape _selectedShape;
        private readonly List<Shape> _allShapes = new List<Shape>();
        private readonly ShapeGenerator _generator = new ShapeGenerator();
        private readonly FilmRental _rental = new FilmRental();

        public MainForm()
        {
            InitializeComponent();
            InitializeCustomState();
        }

        // Начальные данные, которые нельзя задать в дизайнере «красиво»
        private void InitializeCustomState()
        {
            // Вкладка 1: заполняем TXT примером с корректным хешем
            string body = "This is a sample article about design patterns.";
            txtIn.Text =
                "Title: Design Patterns\r\n" +
                "Authors: Ivanov I., Petrov P.\r\n" +
                "Text: " + body + "\r\n" +
                "Hash: " + HashUtil.ComputeHash(body) + "\r\n";

            // Вкладка 2: список языков
            cmbLang.Items.AddRange(new object[] { "Russian", "English", "German" });
            cmbLang.SelectedIndex = 1;

            // Вкладка 4: подписка на событие лифта
            Elevator.Instance.FloorChanged += Elevator_FloorChanged;
            lblCurrent.Text = "Лифт на этаже: " + Elevator.Instance.CurrentFloor;
        }

        // ==============================================================
        // ВКЛАДКА 1. BUILDER
        // ==============================================================
        private void btnConvert_Click(object sender, EventArgs e)
        {
            try
            {
                var builder = new TxtArticleBuilder();
                var director = new ArticleDirector(builder);
                var article = director.ConstructFromTxt(txtIn.Text);

                bool ok = ArticleJsonConverter.ValidateHash(article);

                if (ok)
                {
                    lblStatus.Text = "✔ Хеш корректен";
                    lblStatus.ForeColor = Color.Green;
                }
                else
                {
                    // ВЫЧИСЛЯЕМ ПРАВИЛЬНЫЙ ХЕШ И ПОКАЗЫВАЕМ ЕГО ПОЛЬЗОВАТЕЛЮ
                    string correctHash = HashUtil.ComputeHash(article.Text);

                    // Чтобы текст поместился, можно вывести его в MessageBox
                    MessageBox.Show(
                        $"Текущий хеш в тексте НЕВЕРНЫЙ.\n\n" +
                        $"Правильный хеш для этого текста:\n{correctHash}\n\n" +
                        $"Скопируйте его и вставьте в строку 'Hash:'",
                        "Подсказка", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    lblStatus.Text = "✘ Хеш НЕ совпадает!";
                    lblStatus.ForeColor = Color.Red;
                }

                txtOut.Text = ArticleJsonConverter.ToJson(article);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBadHash_Click(object sender, EventArgs e)
        {
            // ИСПРАВЛЕНО: Более надежное разбиение строк и поиск без учета регистра
            var lines = txtIn.Text.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().StartsWith("Hash:", StringComparison.OrdinalIgnoreCase))
                {
                    lines[i] = "Hash: DEADBEEFDEADBEEFDEADBEEFDEADBEEF"; // Убрали лишний \r
                }
            }
            txtIn.Text = string.Join(Environment.NewLine, lines);
        }

        // ==============================================================
        // ВКЛАДКА 2. ABSTRACT FACTORY
        // ==============================================================
        private void btnOrder_Click(object sender, EventArgs e)
        {
            try
            {
                // ИСПРАВЛЕНО: Защита от NullReferenceException, если язык не выбран
                if (cmbLang.SelectedItem == null)
                {
                    MessageBox.Show("Пожалуйста, выберите язык.", "Внимание",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var film = _rental.OrderFilm(txtFilm.Text, cmbLang.SelectedItem.ToString());
                lblResult.Text = film.ToString();
                lstHistory.Items.Add(film.ToString());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ==============================================================
        // ВКЛАДКА 3. FACTORY METHOD + PROTOTYPE
        // ==============================================================
        private void btnGenerate_Click(object sender, EventArgs e)
        {
            var shape = _generator.GenerateRandom();
            _allShapes.Add(shape);
            listShapes.Items.Add(string.Format("{0}. {1}", _allShapes.Count, shape));

            // ИСПРАВЛЕНО: Автоматически выделяем только что созданную фигуру,
            // чтобы она сразу отрисовалась на холсте.
            listShapes.SelectedIndex = listShapes.Items.Count - 1;
        }

        private void btnClone_Click(object sender, EventArgs e)
        {
            if (listShapes.SelectedIndex < 0) return;
            var original = _allShapes[listShapes.SelectedIndex];
            var clone = original.Clone();
            _allShapes.Add(clone);
            listShapes.Items.Add(string.Format(
                "{0}. {1} (копия #{2})",
                _allShapes.Count, clone, listShapes.SelectedIndex + 1));

            // Выделяем клона
            listShapes.SelectedIndex = listShapes.Items.Count - 1;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            _allShapes.Clear();
            listShapes.Items.Clear();
            _selectedShape = null;
            canvas.Invalidate();
        }

        private void listShapes_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnClone.Enabled = listShapes.SelectedIndex >= 0;
            _selectedShape = listShapes.SelectedIndex >= 0
                ? _allShapes[listShapes.SelectedIndex]
                : null;
            canvas.Invalidate();
        }

        private void canvas_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(canvas.BackColor);

            if (_selectedShape == null) return;

            const int cell = 30;
            const int offsetX = 30;
            const int offsetY = 40;

            using (var normalBrush = new SolidBrush(Color.CornflowerBlue))
            using (var superBrush = new SolidBrush(Color.OrangeRed))
            using (var pen = new Pen(Color.Black, 1))
            using (var font = new Font("Segoe UI", 10, FontStyle.Bold))
            {
                var brush = _selectedShape.IsSuper ? superBrush : normalBrush;

                foreach (var c in _selectedShape.Cells)
                {
                    var rect = new Rectangle(
                        offsetX + c.Item1 * cell,
                        offsetY + c.Item2 * cell,
                        cell, cell);
                    g.FillRectangle(brush, rect);
                    g.DrawRectangle(pen, rect);
                }

                g.DrawString(_selectedShape.ToString(), font, Brushes.Black, 10, 10);
            }
        }

        // ==============================================================
        // ВКЛАДКА 4. SINGLETON
        // ==============================================================
        private void Elevator_FloorChanged(int from, int to)
        {
            // ИСПРАВЛЕНО: Проверка на кросс-поточность (если лифт работает через Timer)
            if (InvokeRequired)
            {
                Invoke(new Action<int, int>(Elevator_FloorChanged), from, to);
                return;
            }

            lblCurrent.Text = "Лифт на этаже: " + Elevator.Instance.CurrentFloor;
            txtLog.AppendText(string.Format(
                "[{0:HH:mm:ss}] лифт: {1} → {2}\r\n",
                DateTime.Now, from, to));
        }

        private void btnBuild_Click(object sender, EventArgs e)
        {
            Building.Instance.Reset();

            for (int i = 1; i <= 5; i++)
            {
                var floor = new Floor(i);
                floor.AddRoom(new Room("Помещение " + i + "-1"));
                floor.AddRoom(new Room("Помещение " + i + "-2"));
                Building.Instance.AddFloor(floor);
            }

            numFloor.Maximum = 5;
            lblCurrent.Text = "Лифт на этаже: " + Elevator.Instance.CurrentFloor;
            RefreshTree();

            bool sameBuilding = ReferenceEquals(Building.Instance, Building.Instance);
            bool sameElevator = ReferenceEquals(
                Building.Instance.Elevator,
                Building.Instance.Floors[0].Elevator);

            lblSingleton.Text = string.Format(
                "Building Singleton: {0} | Elevator Singleton (здание == этаж): {1}",
                sameBuilding, sameElevator);
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            Building.Instance.Reset();
            treeBuilding.Nodes.Clear();
            txtLog.Clear();
            lblCurrent.Text = "Лифт на этаже: 1";
            lblSingleton.Text = "";
        }

        private void btnCall_Click(object sender, EventArgs e)
        {
            if (Building.Instance.Floors.Count == 0)
            {
                MessageBox.Show("Сначала постройте здание.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            Elevator.Instance.MoveTo((int)numFloor.Value);
        }

        private void RefreshTree()
        {
            treeBuilding.BeginUpdate();
            treeBuilding.Nodes.Clear();

            var root = new TreeNode(Building.Instance.Name);
            foreach (var f in Building.Instance.Floors)
            {
                var fNode = new TreeNode("Этаж " + f.Number);
                foreach (var r in f.Rooms)
                    fNode.Nodes.Add(new TreeNode(r.Name));
                root.Nodes.Add(fNode);
            }
            treeBuilding.Nodes.Add(root);
            treeBuilding.ExpandAll();

            treeBuilding.EndUpdate();
        }
    }
}
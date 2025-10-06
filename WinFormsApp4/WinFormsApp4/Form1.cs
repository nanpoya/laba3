using System;
using System.Drawing;
using System.Windows.Forms;

namespace QueueMergerApp
{
    public partial class MainForm : Form
    {
        private const int QueueMaxSize = 100;
        private MyQueue queue1;
        private MyQueue queue2;
        private MyQueue mergedQueue;

        public MainForm()
        {
            InitializeQueues();
            InitializeComponent();
        }

        private void InitializeQueues()
        {
            queue1 = new MyQueue(QueueMaxSize);
            queue2 = new MyQueue(QueueMaxSize);
            mergedQueue = new MyQueue(QueueMaxSize * 2);
        }

        // Обработчик нажатия Enter в поле ввода
        private void TxtSurname_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                AddToQueue(queue1, lstQueue1, "первую");
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        // Обработчик добавления в первую очередь
        private void BtnAddToQueue1_Click(object sender, EventArgs e)
        {
            AddToQueue(queue1, lstQueue1, "первую");
        }

        // Обработчик добавления во вторую очередь
        private void BtnAddToQueue2_Click(object sender, EventArgs e)
        {
            AddToQueue(queue2, lstQueue2, "вторую");
        }

        // Общий метод добавления в очередь
        private void AddToQueue(MyQueue queue, ListBox listBox, string queueName)
        {
            string surname = txtSurname.Text.Trim();

            if (string.IsNullOrWhiteSpace(surname))
            {
                MessageBox.Show("Пожалуйста, введите фамилию клиента!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSurname.Focus();
                return;
            }

            try
            {
                queue.Insert(surname);
                UpdateListBox(listBox, queue);

                lblStatus.Text = $"✅ Добавлен клиент '{surname}' в {queueName} очередь. " +
                               $"Всего клиентов: {queue.Count}";

                txtSurname.Clear();
                txtSurname.Focus();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Метод обновления ListBox для MyQueue
        private void UpdateListBox(ListBox listBox, MyQueue queue)
        {
            listBox.Items.Clear();

            if (queue.Empty()) return;

            string[] queueArray = queue.ToArray();
            for (int i = 0; i < queueArray.Length; i++)
            {
                listBox.Items.Add($"{i + 1}. {queueArray[i]}");
            }
        }

        // Обработчик объединения очередей
        private void BtnMergeQueues_Click(object sender, EventArgs e)
        {
            if (queue1.Empty() && queue2.Empty())
            {
                MessageBox.Show("Обе очереди пусты! Добавьте клиентов в очереди.", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                mergedQueue = MergeQueuesAlternating(queue1, queue2);
                UpdateListBox(lstMergedQueue, mergedQueue);

                lblStatus.Text = $"🔄 Очереди объединены! Результат: {mergedQueue.Count} клиентов " +
                               $"(из 1-й очереди: {queue1.Count}, из 2-й очереди: {queue2.Count})";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при объединении очередей: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Метод для слияния очередей через одного с использованием MyQueue
        private MyQueue MergeQueuesAlternating(MyQueue q1, MyQueue q2)
        {
            MyQueue result = new MyQueue(QueueMaxSize * 2);

            // Создаем временные копии для обхода
            MyQueue temp1 = CopyQueue(q1);
            MyQueue temp2 = CopyQueue(q2);

            // Чередуем элементы пока обе очереди не пусты
            while (!temp1.Empty() && !temp2.Empty())
            {
                result.Insert(temp1.Remove());
                result.Insert(temp2.Remove());
            }

            // Добавляем оставшиеся элементы из первой очереди
            while (!temp1.Empty())
            {
                result.Insert(temp1.Remove());
            }

            // Добавляем оставшиеся элементы из второй очереди
            while (!temp2.Empty())
            {
                result.Insert(temp2.Remove());
            }

            return result;
        }

        // Вспомогательный метод для копирования очереди
        private MyQueue CopyQueue(MyQueue source)
        {
            MyQueue copy = new MyQueue(QueueMaxSize);
            string[] sourceArray = source.ToArray();

            foreach (string item in sourceArray)
            {
                copy.Insert(item);
            }

            return copy;
        }

        // Обработчик очистки всех очередей
        private void BtnClearAll_Click(object sender, EventArgs e)
        {
            queue1.Clear();
            queue2.Clear();
            mergedQueue.Clear();

            lstQueue1.Items.Clear();
            lstQueue2.Items.Clear();
            lstMergedQueue.Items.Clear();

            lblStatus.Text = "Все очереди очищены. Готов к новой работе.";
            txtSurname.Focus();
        }
    }
    public class MyQueue
    {
        private int maxSize;
        private string[] Q;
        private int F = 0, R = -1;

        public MyQueue(int max_Size)
        {
            maxSize = max_Size;
            Q = new string[maxSize];
        }

        public void Insert(string x)
        {
            if (R + 1 >= maxSize)
            {
                throw new InvalidOperationException("Queue is full");
            }
            Q[++R] = x;
        }

        public string Remove()
        {
            if (Empty())
            {
                throw new InvalidOperationException("Queue is empty");
            }
            return Q[F++];
        }

        public bool Empty()
        {
            return F > R;
        }

        public int Count
        {
            get
            {
                if (Empty()) return 0;
                return R - F + 1;
            }
        }

        public string[] ToArray()
        {
            if (Empty()) return Array.Empty<string>();

            string[] result = new string[Count];
            for (int i = 0; i < Count; i++)
            {
                result[i] = Q[F + i];
            }
            return result;
        }

        public void Clear()
        {
            F = 0;
            R = -1;
        }
    }

}

using PilotNotes.Core;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Лаба3
{
    public partial class Form1 : Form
    {
        private List<Note> allNotes = new();
        private readonly INoteStore store;
        private bool isDirty = false;

        public Form1()
        {
            InitializeComponent();

            // Настройка пути для JSON
            string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PilotNotes.WinForms");
            Directory.CreateDirectory(folder);
            string filePath = Path.Combine(folder, "notes.json");
            store = new JsonNoteStore(filePath);

            try
            {
                allNotes = store.Load();
                RenderNotes();
                lblStatus.Text = "Загружено при запуске.";
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Ошибка загрузки: " + ex.Message;
            }
        }

        private void RenderNotes()
        {
            // Запоминаем, какую заметку выбрал пользователь (по ссылке)
            Note? currentSelection = lstNotes.SelectedItem as Note;

            // Отвязываем источник данных, чтобы обновить список
            lstNotes.DataSource = null;
            lstNotes.DataSource = NoteRules.Find(allNotes, txtQuery.Text);
            lstNotes.DisplayMember = nameof(Note.Text);

            // Восстанавливаем выбор, если он был
            if (currentSelection != null && lstNotes.Items.Contains(currentSelection))
            {
                lstNotes.SelectedItem = currentSelection;
            }

            lblCount.Text = $"Показано: {lstNotes.Items.Count}. Всего: {allNotes.Count}";
            lblSaveState.Text = isDirty ? "Есть несохраненные изменения" : "Все сохранено";
            btnAdd.Enabled = !string.IsNullOrWhiteSpace(txtDraft.Text);
            btnDelete.Enabled = lstNotes.SelectedItem != null;
        }

        private void txtDraft_TextChanged(object sender, EventArgs e)
        {
            btnAdd.Enabled = !string.IsNullOrWhiteSpace(txtDraft.Text);
        }

        private void txtQuery_TextChanged(object sender, EventArgs e)
        {
            RenderNotes();
        }

        private void lstNotes_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnDelete.Enabled = lstNotes.SelectedItem != null;
        }

        private void btnAdd_Click(object sender, EventArgs e) // добавление
        {
            try
            {
                string text = NoteRules.CleanText(txtDraft.Text);
                allNotes.Add(new Note { Id = NoteRules.NextId(allNotes), Text = text });
                isDirty = true;
                txtDraft.Clear();
                RenderNotes();
                lblStatus.Text = "Заметка добавлена.";
            }
            catch (Exception ex) { lblStatus.Text = ex.Message; }
        }

        private void btnDelete_Click(object sender, EventArgs e) // удаление
        {
            if (lstNotes.SelectedItem is not Note selected) return;

            // Удаляем именно по Id, чтобы удалить только выбранную копию, а не все одинаковые
            allNotes.RemoveAll(n => n.Id == selected.Id);
            isDirty = true;
            RenderNotes();
            lblStatus.Text = "Заметка удалена.";
        }

        private void btnSearch_Click(object sender, EventArgs e) => RenderNotes();

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtQuery.Clear();
            RenderNotes();
        }

        private void btnSave_Click(object sender, EventArgs e) // сохранение
        {
            try
            {
                store.Save(allNotes);
                isDirty = false; // показывает менялось ли что-то с последнего сохранения
                RenderNotes();
                lblStatus.Text = "Успешно сохранено.";
            }
            catch (Exception ex) { lblStatus.Text = "Ошибка: " + ex.Message; }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            if (isDirty)
            {
                MessageBox.Show("Сначала сохраните изменения.", "Внимание");
                return;
            }
            try
            {
                allNotes = store.Load();
                txtQuery.Clear();
                txtDraft.Clear();
                RenderNotes();
                lblStatus.Text = "Успешно загружено.";
            }
            catch (Exception ex) { lblStatus.Text = "Ошибка: " + ex.Message; }
        }
    }
}
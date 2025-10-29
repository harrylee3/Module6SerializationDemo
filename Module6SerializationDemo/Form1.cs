using System.Text.Json;
using System.Xml.Serialization;
namespace Module6SerializationDemo
{
    public partial class Form1 : Form
    {
        Student newStudent;
        List <Student> studentList = new List <Student> ();
        string jsonPath = @"C:\Temp\json";
        string xmlPath = @"C:\Temp\xml";
        public Form1()
        {
            InitializeComponent();
            studentListDataGridView.DataSource = studentList;

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void createStudentButton_Click(object sender, EventArgs e)
        {
            newStudent = new Student()
            {
                StudentId = int.Parse(studentIdTextBox.Text),
                FirstName = firstNameTextBox.Text,
                LastName = lastNameTextBox.Text,
                Age = int.Parse(ageTextBox.Text),
                Major = majorTextBox.Text
            };
            studentList.Add(newStudent);
            studentListDataGridView.DataSource = null;
            studentListDataGridView.DataSource = studentList;
            MessageBox.Show("Student object created and added to list!");
        }

        private void jsonSerializeButton_Click(object sender, EventArgs e)
        {
            if (File.Exists(jsonPath))
            {
                File.Delete(jsonPath);
            }
            FileStream jsonStream = new FileStream(jsonPath, FileMode.CreateNew, FileAccess.Write);
            JsonSerializer.Serialize<List<Student>>(jsonStream, studentList);
            jsonStream.Close();
            MessageBox.Show("Student object serialized to JSON.");
        }

        private void jsonDeserializeButton_Click(object sender, EventArgs e)
        {
            FileStream jsonStream = new FileStream(jsonPath, FileMode.Open, FileAccess.Read);
            var deserializedStudentList = JsonSerializer.Deserialize<List<Student>>(jsonStream);
            foreach (var student in deserializedStudentList)
                {
                    MessageBox.Show($"""
                    ID: {student.StudentId}
                    Name: {student.FirstName} {student.LastName}
                    Age: {student.Age}
                    Major: {student.Major}
                    """);
                }            
            jsonStream.Close();
        }

        private void xmlSerializeButton_Click(object sender, EventArgs e)
        {
            FileStream xmlstream = null;
            try
            {
                if (File.Exists(xmlPath))
                {
                    File.Delete(xmlPath);
                }
                xmlstream = new FileStream(xmlPath, FileMode.CreateNew, FileAccess.Write);
                XmlSerializer xmlser = new XmlSerializer(typeof(List<Student>));
                xmlser.Serialize(xmlstream, studentList);
                MessageBox.Show("XML Serialization Completed");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                xmlstream?.Close();
            }
        }

        private void xmlDeserializeButton_Click(object sender, EventArgs e)
        {
            FileStream xmlstream = new FileStream(xmlPath, FileMode.Open, FileAccess.Read);
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<Student>));
            var deserializedStudentList = xmlSerializer.Deserialize(xmlstream) as List<Student>;
            //MessageBox.Show($"Student Details:\nID:{studentobj.StudentId}\nName:{studentobj.FirstName} {studentobj.LastName}\nAge:{studentobj.Age}\nMajor:{studentobj.Major}");
            foreach (var student in deserializedStudentList)
            {
                MessageBox.Show($"""
                    ID: {student.StudentId}
                    Name: {student.FirstName} {student.LastName}
                    Age: {student.Age}
                    Major: {student.Major}
                    """);
            }
            xmlstream.Close();
        }
    }
}


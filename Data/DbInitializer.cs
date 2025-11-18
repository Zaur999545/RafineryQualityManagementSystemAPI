using RafineryQualityManamentSystemAPI.Models;

namespace RafineryQualityManamentSystemAPI.Data
{
    public static class DbInitializer
    {
        public static void Initialize(RafineryContext context)
        {
            // Əgər artıq məlumat varsa heç nə etmirik
            if (context.Areas.Any())
                return;

            // --- Sahələr (Areas) ---
            var areas = new List<Area>
            {
                new Area { Name = "Xam neft emalı sahəsi" },
                new Area { Name = "Yığım və saxlanma bölməsi" },
                new Area { Name = "Texniki istismar sahəsi" }
            };
            context.Areas.AddRange(areas);
            context.SaveChanges();

            // --- Avadanlıqlar (Equipments) ---
            var equipments = new List<Equipment>
            {
                new Equipment { Name = "Kompresor A", AreaId = areas[0].Id },
                new Equipment { Name = "Nasos B", AreaId = areas[1].Id },
                new Equipment { Name = "Qızdırıcı C", AreaId = areas[2].Id }
            };
            context.Equipments.AddRange(equipments);
            context.SaveChanges();

            // --- Nəzarət Formları (Control Forms) ---
            var controlForms = new List<ControlForm>
            {
                new ControlForm { FormName = "Gündəlik yoxlama formu" },
                new ControlForm { FormName = "Həftəlik texniki baxış formu" }
            };
            context.ControlForms.AddRange(controlForms);
            context.SaveChanges();

            // --- Suallar (Questions) ---
            var questions = new List<Question>
            {
                new Question { Text = "Pressur normaldır?", Type = "YesNo", ControlFormId = controlForms[0].Id },
                new Question { Text = "Temperatur ölçüsü?", Type = "Number", ControlFormId = controlForms[0].Id }
            };
            context.Questions.AddRange(questions);
            context.SaveChanges();

            // --- Cavablar (Answers) ---
            var answers = new List<Answer>
            {
                new Answer { Text = "Bəli", IsCorrect = true, QuestionId = questions[0].Id, Value = "Yes" },
                new Answer { Text = "100", IsCorrect = true, QuestionId = questions[1].Id, Value = "100" }
            };
            context.Answers.AddRange(answers);
            context.SaveChanges();

            // --- Keyfiyyət Hesabatları (Quality Reports) ---
            var reports = new List<QualityReport>
            {
                new QualityReport 
                { 
                    ReportName = "Təzyiq testi", 
                    Status = "Normal", 
                    AreaId = areas[0].Id, 
                    EquipmentId = equipments[0].Id 
                },
                new QualityReport 
                { 
                    ReportName = "Temperatur yoxlanışı", 
                    Status = "Diqqət tələb edir", 
                    AreaId = areas[1].Id, 
                    EquipmentId = equipments[1].Id 
                }
            };
            context.QualityReports.AddRange(reports);
            context.SaveChanges();

            Console.WriteLine("✅ Məlumat bazasına nümunə məlumatlar uğurla əlavə olundu.");
        }
    }
}


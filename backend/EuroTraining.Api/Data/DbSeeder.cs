using EuroTraining.Api.Domain;
using EuroTraining.Api.Domain.Entities;

namespace EuroTraining.Api.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        // Vouchers and quiz questions are seeded independently so existing databases also receive them.
        SeedVouchers(db);
        QuizSeedData.Seed(db);

        // Only seed if tables are empty
        if (db.Branches.Any()) return;

        // 1. Branches
        var branches = SeedData.GetBranches();
        db.Branches.AddRange(branches);
        db.SaveChanges();

        // 2. Courses
        var courses = SeedData.GetCourses();
        db.Courses.AddRange(courses);
        db.SaveChanges();

        // 3. Trainers
        var trainerData = SeedData.GetTrainerData();
        var trainers = trainerData.Select(t => new Trainer
        {
            FullName = t.TrainerName,
            Email = t.Email,
            Phone = t.Phone,
            Specializations = t.Specializations,
            Certifications = t.Certifications,
            BranchId = branches[t.BranchIndex].Id
        }).ToList();
        db.Trainers.AddRange(trainers);
        db.SaveChanges();

        // 4. Rooms
        var roomData = SeedData.GetRoomData();
        var rooms = roomData.Select(r => new Room
        {
            Name = r.Name,
            Type = r.Type,
            Capacity = r.Capacity,
            BranchId = branches[r.BranchIndex].Id
        }).ToList();
        db.Rooms.AddRange(rooms);
        db.SaveChanges();

        // 5. CourseSeries
        var baseDate = SeedData.BaseDate;
        var courseDict = courses.ToDictionary(c => c.Slug);
        var trainersByBranch = trainers.GroupBy(t => t.BranchId)
            .ToDictionary(g => g.Key, g => g.ToList());

        var seriesData = SeedData.GetSeriesData();
        var seriesList = new List<CourseSeries>();
        foreach (var s in seriesData)
        {
            if (!courseDict.TryGetValue(s.CourseSlug, out var course)) continue;
            var branch = branches[s.BranchIndex];
            var branchTrainers = trainersByBranch.TryGetValue(branch.Id, out var bt) ? bt : new List<Trainer>();
            var trainer = branchTrainers.Count > 0 ? branchTrainers[0] : null;

            seriesList.Add(new CourseSeries
            {
                CourseId = course.Id,
                BranchId = branch.Id,
                StartDate = baseDate.AddDays(s.StartOffsetDays),
                EndDate = baseDate.AddDays(s.EndOffsetDays),
                Capacity = s.Capacity,
                SeatsTaken = s.SeatsTaken,
                Status = SeriesStatus.Open,
                TrainerId = trainer?.Id
            });
        }
        db.CourseSeries.AddRange(seriesList);
        db.SaveChanges();

        // 6. Users
        var timisoardBranch = branches.First(b => b.IsHeadquarters);
        var aradBranch = branches.First(b => b.Name == "Arad");

        var users = new List<User>
        {
            new User
            {
                FullName = "Administrator",
                Email = "admin@eurotraining.ro",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                Role = UserRole.Admin,
                BranchId = timisoardBranch.Id,
                CreatedAt = DateTime.UtcNow
            },
            new User
            {
                FullName = "Operator Arad",
                Email = "operator.arad@eurotraining.ro",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Operator123!"),
                Role = UserRole.Operator,
                BranchId = aradBranch.Id,
                CreatedAt = DateTime.UtcNow
            }
        };
        db.Users.AddRange(users);
        db.SaveChanges();
    }

    private static void SeedVouchers(AppDbContext db)
    {
        if (db.Vouchers.Any()) return;

        db.Vouchers.AddRange(
            new Voucher
            {
                Code = "EDU2026",
                DiscountPercent = 50,
                Description = "Campania educațională 2026 — 50% reducere",
                Status = VoucherStatus.Active,
                ExpiresAt = new DateOnly(2026, 12, 31),
                MaxUses = 100,
                UsedCount = 0,
                CreatedAt = DateTime.UtcNow
            },
            new Voucher
            {
                Code = "WELCOME10",
                DiscountPercent = 10,
                Description = "Reducere de bun venit — 10%",
                Status = VoucherStatus.Active,
                ExpiresAt = null,
                MaxUses = 1000,
                UsedCount = 0,
                CreatedAt = DateTime.UtcNow
            }
        );
        db.SaveChanges();
    }
}

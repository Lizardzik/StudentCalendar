using Microsoft.EntityFrameworkCore;
using StudentCalendar.Domain.Entities;

namespace StudentCalendar.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Subject> Subjects => Set<Subject>();
    public DbSet<ScheduleSession> ScheduleSessions => Set<ScheduleSession>();
    public DbSet<ProjectTask> ProjectTasks => Set<ProjectTask>();
    public DbSet<ExamItem> ExamItems => Set<ExamItem>();
    public DbSet<StudyNoteFile> StudyNoteFiles => Set<StudyNoteFile>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ScheduleSession>()
            .HasOne(session => session.Subject)
            .WithMany(subject => subject.Sessions)
            .HasForeignKey(session => session.SubjectId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<ProjectTask>()
            .HasOne(project => project.Subject)
            .WithMany(subject => subject.Projects)
            .HasForeignKey(project => project.SubjectId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ExamItem>()
            .HasOne(exam => exam.Subject)
            .WithMany(subject => subject.Exams)
            .HasForeignKey(exam => exam.SubjectId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<StudyNoteFile>()
            .HasOne(note => note.Subject)
            .WithMany(subject => subject.Notes)
            .HasForeignKey(note => note.SubjectId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
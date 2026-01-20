using System;
using System.Collections.ObjectModel;
using System.Reactive;
using RasadkaStudent.Models;
using RasadkaStudent.ViewModels;
using ReactiveUI;
using RasadkaStudent.Models;

namespace SittingStudent.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
   private string _fio;
   ObservableCollection<string> _students = new ObservableCollection<string>();
   ObservableCollection<Pair> _pairs = new ObservableCollection<Pair>();
   Pair _selectedPair;
   public ReactiveCommand<Unit, Unit> AddStudentCommand { get; }
   public ReactiveCommand<Unit, Unit> RandomStudentCommand { get; }
   public ReactiveCommand<Unit, Unit> DeletePairCommand { get; }
   public MainWindowViewModel()
   {
      DeletePairCommand = ReactiveCommand.Create((() =>
      {
         Pairs.Remove(SelectedPair);
      }));
      AddStudentCommand = ReactiveCommand.Create(() =>
      {
         if (Fio != "")
         {
            _students.Add(Fio);
            Fio = "";
         }
      });
      RandomStudentCommand = ReactiveCommand.Create(() =>
      {
         Random rnd = new Random();
         while (Students.Count > 0)
         {
            if (Students.Count == 1)
            {
               Pair pair = new Pair
               {
                  First = Students[0],
                  Second = null
               };
               Students.RemoveAt(0);
               Pairs.Add(pair);
            }
            else
            {
               var p1 = Students[rnd.Next(0, Students.Count)];
               Students.Remove(p1);
               var p2 = Students[rnd.Next(0, Students.Count)];
               Students.Remove(p2);
               Pair pair = new Pair
               {
                  First = p1,
                  Second = p2
               };
               Pairs.Add(pair);
            }
         }
      });
   }

   public string Fio
   {
      get => _fio;
      set => this.RaiseAndSetIfChanged(ref _fio, value);
   }

   public ObservableCollection<string> Students
   {
      get => _students;
      set => this.RaiseAndSetIfChanged(ref _students, value);
   }

   public ObservableCollection<Pair> Pairs
   {
      get => _pairs;
      set => this.RaiseAndSetIfChanged(ref _pairs, value);
   }

   public Pair SelectedPair
   {
      get => _selectedPair;
      set => _selectedPair = value;
   }
}
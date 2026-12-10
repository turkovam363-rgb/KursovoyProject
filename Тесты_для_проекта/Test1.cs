using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Курсовой_проект;
using Курсовой_проект.Models;
using Курсовой_проект.ViewModels;

namespace Тесты_для_проекта
{
    [TestClass]
    public class NovelTests
    {
        [TestMethod]
        public void HateOverlayController_ActivatesOnlyForClimaxRange()
        {
            var controller = new HateOverlayController();

            controller.UpdateForDialogueId(100);
            Assert.IsFalse(controller.IsActive);

            controller.UpdateForDialogueId(2051);
            Assert.IsTrue(controller.IsActive);

            controller.UpdateForDialogueId(2055);
            Assert.IsTrue(controller.IsActive);

            controller.UpdateForDialogueId(2058);
            Assert.IsTrue(controller.IsActive);

            controller.UpdateForDialogueId(2060);
            Assert.IsFalse(controller.IsActive);
        }

        [TestMethod]
        public void GameSettings_UpdatesPropertiesAndRaisesPropertyChanged()
        {
            var settings = new GameSettings();
            var changedProperties = new List<string?>();
            settings.PropertyChanged += (_, args) => changedProperties.Add(args.PropertyName);

            settings.Volume = 0.8;
            settings.TextSize = 26;
            settings.IsMusicMuted = true;

            Assert.AreEqual(0.8, settings.Volume);
            Assert.AreEqual(26, settings.TextSize);
            Assert.IsTrue(settings.IsMusicMuted);

            CollectionAssert.Contains(changedProperties, nameof(GameSettings.Volume));
            CollectionAssert.Contains(changedProperties, nameof(GameSettings.TextSize));
            CollectionAssert.Contains(changedProperties, nameof(GameSettings.IsMusicMuted));
        }

        [TestMethod]
        public void HistoryViewModel_StoresHistoryHandlesNullAndExecutesCloseCommand()
        {
            var mainVm = new MainViewModel();
            var previousView = new DisclaimerViewModel(mainVm);
            mainVm.CurrentView = previousView;

            var items = new List<HistoryItem>
            {
                new HistoryItem { StepId = 1, Speaker = "Ли Сун Хи", Message = "Первая реплика" },
                new HistoryItem { StepId = 2, Speaker = "Автор", Message = "Вторая реплика" }
            };

            var historyVm = new HistoryViewModel(mainVm, previousView, items);
            mainVm.CurrentView = historyVm;

            Assert.AreEqual(2, historyVm.DialogueHistory.Count);
            Assert.AreEqual("Ли Сун Хи", historyVm.DialogueHistory[0].Speaker);

            Assert.IsTrue(historyVm.CloseCommand.CanExecute(null));
            historyVm.CloseCommand.Execute(null);
            Assert.AreSame(previousView, mainVm.CurrentView);

            var nullHistoryVm = new HistoryViewModel(mainVm, previousView, null);
            Assert.IsNotNull(nullHistoryVm.DialogueHistory);
            Assert.AreEqual(0, nullHistoryVm.DialogueHistory.Count);
        }

        [TestMethod]
        public void MainViewModel_ChangesCurrentViewWhenAssignedNewScreen()
        {
            var mainVm = new MainViewModel();
            var newScreen = new DisclaimerViewModel(mainVm);
            bool propertyChangedFired = false;

            mainVm.PropertyChanged += (_, args) =>
            {
                if (args.PropertyName == nameof(MainViewModel.CurrentView))
                {
                    propertyChangedFired = true;
                }
            };

            mainVm.CurrentView = newScreen;

            Assert.IsTrue(propertyChangedFired);
            Assert.AreSame(newScreen, mainVm.CurrentView);
        }
    }
}
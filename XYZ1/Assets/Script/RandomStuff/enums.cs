using System;

public enum TracingMode
{
    FILL,
    LINE
}

public enum StarsNumber
{
    ZERO = 0,
    ONE = 1,
    TWO = 2,
    THREE = 3
}

public enum FillMethod
{
    Radial,
    Linear,
    Point
}
public enum TracingState
{
    Learning,
    Testing
}
public enum TransitionType
{
    None,
    Cloud,
    Bubble,
    Splash,
    NULL
}
public enum SceneType
{
    Logo = 0,
    Tracing = 1,
    UserInput = 2,
    LessonSelector = 3,
    LessonQuiz = 4,
    Transition = 5,
    Video = 6,
    PreIsland = 7,
    AudioText = 8,
    AudioTextRetry = 9,
    AudioTextTracing = 10,
    AudioTextCelebration = 11,
    MiniGameMatch = 12,
    MiniGameMemory = 13,
    ShlokaVideo = 14,
    ShlokaPronunciation = 15,
    ShlokaListeningLesson = 16,
    ShlokaCorrectOrder = 17,
    ShlokaImageSelection = 18,
    ShlokaIslandBalloon = 19,
    ShlokaStory = 20,
    FestivalMatch = 21,
    ShlokaGrowPlant = 22,
    WhatComeNext = 23,
    FromLandToWater = 24,
    FollowPath = 25,
    GuessTheAction = 26,
    DressUp = 27,
    ShlokaIsland = 28,
    HinduCalender = 29,
    KindChoice = 30,
    MeaningMatch = 31,
    IslandPlatformer = 32,
    FlowerOfPatience = 33,
    BalanceMinigame = 34,
    ImageSelectionNew = 35,
    BurnFeeling = 36,
    RightChoice = 37,
    BalanceBeach = 38,
    SelectInOrder = 39,
    ShlokaGoodBad = 40,
    ArrangeSteps = 41,
    SequentialImageSelection = 42,
}
SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @Items TABLE (
 QuizTitle NVARCHAR(150) NOT NULL,
 LessonTitle NVARCHAR(250) NOT NULL,
 QuizDescription NVARCHAR(500) NOT NULL,
 QuestionNumber INT NOT NULL,
 QuestionText NVARCHAR(500) NOT NULL,
 Option1 NVARCHAR(300) NOT NULL,
 Option2 NVARCHAR(300) NOT NULL,
 Option3 NVARCHAR(300) NOT NULL,
 Option4 NVARCHAR(300) NOT NULL,
 CorrectOption INT NOT NULL
);

INSERT INTO @Items (QuizTitle, LessonTitle, QuizDescription, QuestionNumber, QuestionText, Option1, Option2, Option3, Option4, CorrectOption)
VALUES
    (N'Bleeding and Cuts Knowledge Quiz', N'Controlling bleeding from a cut', N'Ten questions based on the lessons about bleeding cuts and nosebleeds.', 1, N'Before helping someone with a bleeding cut, what should you do if possible?', N'Cover the cut with a bandage immediately', N'Wash your hands or put on gloves', N'Raise the injured limb immediately', N'Remove any cloth from the wound', 2),
    (N'Bleeding and Cuts Knowledge Quiz', N'Controlling bleeding from a cut', N'Ten questions based on the lessons about bleeding cuts and nosebleeds.', 2, N'What should you use to apply pressure to a bleeding cut?', N'A dry bandage without pressure', N'A bare finger inside the wound', N'A piece of rolled clothing beneath the limb', N'A clean cloth or gauze', 4),
    (N'Bleeding and Cuts Knowledge Quiz', N'Controlling bleeding from a cut', N'Ten questions based on the lessons about bleeding cuts and nosebleeds.', 3, N'Once you start pressing on a bleeding wound, what does the lesson advise?', N'Keep pressing without lifting to check', N'Lift the cloth every few seconds', N'Stop pressing as soon as the cloth gets wet', N'Replace the cloth every minute', 1),
    (N'Bleeding and Cuts Knowledge Quiz', N'Controlling bleeding from a cut', N'Ten questions based on the lessons about bleeding cuts and nosebleeds.', 4, N'If the cloth over a bleeding wound becomes soaked, what should you do?', N'Take the first cloth off and begin again', N'Leave the wound uncovered', N'Place another cloth on top', N'Wait for the cloth to dry', 3),
    (N'Bleeding and Cuts Knowledge Quiz', N'Controlling bleeding from a cut', N'Ten questions based on the lessons about bleeding cuts and nosebleeds.', 5, N'When does the cut lesson say you may raise an injured limb above heart level?', N'Whenever the cut is on a finger', N'If there is no suspected broken bone', N'Only after removing all dressings', N'Only if the bleeding has stopped completely', 2),
    (N'Bleeding and Cuts Knowledge Quiz', N'Controlling bleeding from a cut', N'Ten questions based on the lessons about bleeding cuts and nosebleeds.', 6, N'What should you do once bleeding from a cut slows?', N'Remove the cloth to expose the cut', N'Press directly on any exposed bone', N'Tilt the person''s head back', N'Secure the cloth with a bandage', 4),
    (N'Bleeding and Cuts Knowledge Quiz', N'Controlling bleeding from a cut', N'Ten questions based on the lessons about bleeding cuts and nosebleeds.', 7, N'Which situation is a reason to call emergency services for bleeding from a cut?', N'Heavy bleeding or bleeding that continues after 10 minutes', N'A clean cloth is available', N'The cut is covered with a bandage', N'The person can sit upright', 1),
    (N'Bleeding and Cuts Knowledge Quiz', N'Controlling bleeding from a cut', N'Ten questions based on the lessons about bleeding cuts and nosebleeds.', 8, N'How should someone with a nosebleed sit?', N'Lie flat with the head back', N'Lean back in a chair', N'Sit upright and lean slightly forward', N'Bend forward with the head below the knees', 3),
    (N'Bleeding and Cuts Knowledge Quiz', N'Controlling bleeding from a cut', N'Ten questions based on the lessons about bleeding cuts and nosebleeds.', 9, N'Where should you pinch the nose to help stop a nosebleed?', N'On the bony bridge for one minute', N'On the soft part below the bony bridge for 10 minutes', N'At the nostril openings for 30 seconds', N'On the forehead above the nose for 10 minutes', 2),
    (N'Bleeding and Cuts Knowledge Quiz', N'Controlling bleeding from a cut', N'Ten questions based on the lessons about bleeding cuts and nosebleeds.', 10, N'When does the nosebleed lesson recommend seeking medical help?', N'If the person breathes through the mouth', N'If the person is seated upright', N'If the nose was pinched for 10 minutes', N'If bleeding lasts over 20 minutes or follows a head injury', 4),
    (N'Minor Burns Knowledge Quiz', N'Treating a minor burn', N'Ten questions on cooling, covering and seeking help for minor burns.', 1, N'What is the first step when helping someone with a minor burn?', N'Move the person away from the heat source', N'Apply a thick cream immediately', N'Cover the burn before cooling it', N'Burst any blister that is visible', 1),
    (N'Minor Burns Knowledge Quiz', N'Treating a minor burn', N'Ten questions on cooling, covering and seeking help for minor burns.', 2, N'What should be used to cool a minor burn?', N'Ice pressed against the skin', N'Butter spread over the area', N'Cool running water', N'A dry towel with no water', 3),
    (N'Minor Burns Knowledge Quiz', N'Treating a minor burn', N'Ten questions on cooling, covering and seeking help for minor burns.', 3, N'For at least how long should you cool a minor burn under running water?', N'5 minutes', N'20 minutes', N'2 minutes', N'10 minutes', 2),
    (N'Minor Burns Knowledge Quiz', N'Treating a minor burn', N'Ten questions on cooling, covering and seeking help for minor burns.', 4, N'What should you do with rings or tight items near a burn before swelling starts?', N'Leave all rings on until the burn has healed', N'Pull them off even if stuck to the skin', N'Wrap them under a tight bandage', N'Remove them if they are not stuck to the skin', 4),
    (N'Minor Burns Knowledge Quiz', N'Treating a minor burn', N'Ten questions on cooling, covering and seeking help for minor burns.', 5, N'What if clothing or an item is stuck to the burned skin?', N'Do not pull it off', N'Pull hard to remove it', N'Cover it with butter', N'Burst nearby blisters first', 1),
    (N'Minor Burns Knowledge Quiz', N'Treating a minor burn', N'Ten questions on cooling, covering and seeking help for minor burns.', 6, N'Which covering is recommended for a cooled minor burn?', N'A thick layer of cream', N'A tight, fluffy wool covering', N'Loose cling film or a clean non-fluffy dressing', N'Ice secured against the skin', 3),
    (N'Minor Burns Knowledge Quiz', N'Treating a minor burn', N'Ten questions on cooling, covering and seeking help for minor burns.', 7, N'Which of these should you avoid putting directly onto a burn?', N'Cool running water', N'Ice', N'A clean non-fluffy dressing', N'Loose cling film', 2),
    (N'Minor Burns Knowledge Quiz', N'Treating a minor burn', N'Ten questions on cooling, covering and seeking help for minor burns.', 8, N'What does the lesson say about burn blisters?', N'Always open them before covering', N'Rub them while cooling', N'Apply butter before popping them', N'Do not burst them', 4),
    (N'Minor Burns Knowledge Quiz', N'Treating a minor burn', N'Ten questions on cooling, covering and seeking help for minor burns.', 9, N'Which burn needs medical help according to the lesson?', N'A burn on the face or hands', N'Any burn that has been cooled for 20 minutes', N'Only a burn that happened outdoors', N'Only a burn without swelling', 1),
    (N'Minor Burns Knowledge Quiz', N'Treating a minor burn', N'Ten questions on cooling, covering and seeking help for minor burns.', 10, N'What should you do if you are unsure how serious a burn is?', N'Assume it never needs attention', N'Apply a cream to test the skin', N'Get medical help', N'Leave the person next to the heat source', 3),
    (N'Fractures Knowledge Quiz', N'Caring for a suspected fracture', N'Ten questions about supporting a suspected broken bone and getting help.', 1, N'What is the main first step for a person with a suspected fracture?', N'Ask them to walk to test the injury', N'Help them stay still', N'Straighten the injured limb', N'Press firmly onto the suspected break', 2),
    (N'Fractures Knowledge Quiz', N'Caring for a suspected fracture', N'Ten questions about supporting a suspected broken bone and getting help.', 2, N'Which position should the injured person remain in?', N'The position most comfortable for them', N'A forced standing position', N'A position that straightens every joint', N'Any position that requires moving the injured limb', 1),
    (N'Fractures Knowledge Quiz', N'Caring for a suspected fracture', N'Ten questions about supporting a suspected broken bone and getting help.', 3, N'If a limb appears bent after an injury, what should you avoid?', N'Calling emergency services', N'Supporting the injured part', N'Using rolled clothing as support', N'Trying to straighten the limb', 4),
    (N'Fractures Knowledge Quiz', N'Caring for a suspected fracture', N'Ten questions about supporting a suspected broken bone and getting help.', 4, N'If a broken bone is visible, what does the lesson tell you not to do?', N'Support the nearby injured area', N'Ask for emergency help', N'Push the bone back in', N'Cover an open wound carefully', 3),
    (N'Fractures Knowledge Quiz', N'Caring for a suspected fracture', N'Ten questions about supporting a suspected broken bone and getting help.', 5, N'Which item can help support an injured part?', N'A heavy weight on the injury', N'Padding or rolled clothing', N'A tight pull that straightens the limb', N'A sharp object placed beneath the bone', 2),
    (N'Fractures Knowledge Quiz', N'Caring for a suspected fracture', N'Ten questions about supporting a suspected broken bone and getting help.', 6, N'How can rolled clothing be used when someone may have a fracture?', N'As padding to support the injured part', N'To force the limb into a new position', N'To press directly on an exposed bone', N'To make the person walk on the injury', 1),
    (N'Fractures Knowledge Quiz', N'Caring for a suspected fracture', N'Ten questions about supporting a suspected broken bone and getting help.', 7, N'What should you use to cover an open wound near a suspected fracture?', N'A hot pack held firmly on the bone', N'A dirty piece of fabric', N'A thick layer of butter', N'A clean dressing', 4),
    (N'Fractures Knowledge Quiz', N'Caring for a suspected fracture', N'Ten questions about supporting a suspected broken bone and getting help.', 8, N'What should you avoid while covering an open wound with a visible bone?', N'Keeping the person still', N'Calling for help', N'Pressing on the bone', N'Using a clean dressing', 3),
    (N'Fractures Knowledge Quiz', N'Caring for a suspected fracture', N'Ten questions about supporting a suspected broken bone and getting help.', 9, N'What does the fracture lesson say to do after supporting the injured person?', N'Ask them to run to test movement', N'Call emergency services', N'Push the bone into place', N'Remove any dressing right away', 2),
    (N'Fractures Knowledge Quiz', N'Caring for a suspected fracture', N'Ten questions about supporting a suspected broken bone and getting help.', 10, N'Which signs does the lesson mention when watching for shock?', N'Pale, clammy skin or a fast pulse', N'A bandage that stays in place', N'Being able to talk normally', N'A comfortable position without movement', 1),
    (N'Sudden Loss of Consciousness Knowledge Quiz', N'A person who has collapsed', N'Ten questions about response checks, breathing and the recovery position.', 1, N'Before approaching someone who has collapsed, what should you check?', N'Their shoes', N'Whether they can stand immediately', N'That the area is safe', N'Whether they have a bandage', 3),
    (N'Sudden Loss of Consciousness Knowledge Quiz', N'A person who has collapsed', N'Ten questions about response checks, breathing and the recovery position.', 2, N'How does the lesson suggest checking for a response?', N'Gently tap their shoulders', N'Give them water', N'Shake them forcefully', N'Try to lift them to standing', 1),
    (N'Sudden Loss of Consciousness Knowledge Quiz', N'A person who has collapsed', N'Ten questions about response checks, breathing and the recovery position.', 3, N'What question does the lesson recommend asking loudly?', N'Are you hungry?', N'Can you hear me?', N'Do you want to walk?', N'Is your leg hurting?', 2),
    (N'Sudden Loss of Consciousness Knowledge Quiz', N'A person who has collapsed', N'Ten questions about response checks, breathing and the recovery position.', 4, N'If the collapsed person does not respond, what should you do?', N'Leave them alone to rest', N'Wait until they stand up', N'Move them into a chair', N'Shout for help and call emergency services', 4),
    (N'Sudden Loss of Consciousness Knowledge Quiz', N'A person who has collapsed', N'Ten questions about response checks, breathing and the recovery position.', 5, N'How should you begin opening the airway according to the lesson?', N'Turn the head sharply to one side', N'Push down on the chest', N'Gently tilt the head back', N'Press on the abdomen', 3),
    (N'Sudden Loss of Consciousness Knowledge Quiz', N'A person who has collapsed', N'Ten questions about response checks, breathing and the recovery position.', 6, N'Which additional action helps open the airway in the lesson?', N'Lift the chin', N'Pinch the nose for 10 minutes', N'Raise an injured limb', N'Apply a dressing', 1),
    (N'Sudden Loss of Consciousness Knowledge Quiz', N'A person who has collapsed', N'Ten questions about response checks, breathing and the recovery position.', 7, N'How does the lesson describe checking for normal breathing?', N'Count how many times the person speaks', N'Look, listen and feel', N'Check only the hands', N'Ask the person to walk', 2),
    (N'Sudden Loss of Consciousness Knowledge Quiz', N'A person who has collapsed', N'Ten questions about response checks, breathing and the recovery position.', 8, N'For up to how long should you check for normal breathing?', N'30 seconds', N'20 seconds', N'2 minutes', N'10 seconds', 4),
    (N'Sudden Loss of Consciousness Knowledge Quiz', N'A person who has collapsed', N'Ten questions about response checks, breathing and the recovery position.', 9, N'If an unresponsive person is breathing normally, what position does the lesson recommend?', N'Standing with support', N'Seated upright without support', N'On their side in the recovery position', N'Face down with their head covered', 3),
    (N'Sudden Loss of Consciousness Knowledge Quiz', N'A person who has collapsed', N'Ten questions about response checks, breathing and the recovery position.', 10, N'What should you do if the collapsed person is not breathing normally?', N'Start CPR', N'Wait quietly for them to wake', N'Give them something to eat', N'Raise their arm above heart level', 1),
    (N'Choking Knowledge Quiz', N'Helping a choking adult', N'Ten questions on coughing, back blows, abdominal thrusts and emergency action.', 1, N'If a choking adult can still cough, speak or breathe, what should you encourage?', N'Immediate abdominal thrusts', N'Drinking water quickly', N'Lying flat', N'Keeping coughing', 4),
    (N'Choking Knowledge Quiz', N'Helping a choking adult', N'Ten questions on coughing, back blows, abdominal thrusts and emergency action.', 2, N'If a choking adult cannot cough, speak or breathe, what position is used for back blows?', N'Lying flat on the back', N'Leaning forward', N'Standing with the head tilted back', N'Sitting with the chin raised', 2),
    (N'Choking Knowledge Quiz', N'Helping a choking adult', N'Ten questions on coughing, back blows, abdominal thrusts and emergency action.', 3, N'How many back blows should you give at a time according to the lesson?', N'Up to 5', N'Exactly 20', N'Only 1', N'At least 15', 1),
    (N'Choking Knowledge Quiz', N'Helping a choking adult', N'Ten questions on coughing, back blows, abdominal thrusts and emergency action.', 4, N'Where should firm back blows be delivered?', N'The lower abdomen', N'The front of the neck', N'Between the shoulder blades', N'The centre of the chest', 3),
    (N'Choking Knowledge Quiz', N'Helping a choking adult', N'Ten questions on coughing, back blows, abdominal thrusts and emergency action.', 5, N'If back blows fail to clear the blockage, what is the next action in the lesson?', N'Offer food to swallow', N'Ask the person to lie flat', N'Stop helping and leave', N'Give up to 5 abdominal thrusts', 4),
    (N'Choking Knowledge Quiz', N'Helping a choking adult', N'Ten questions on coughing, back blows, abdominal thrusts and emergency action.', 6, N'Where should you stand when giving abdominal thrusts to a choking adult?', N'Beside them at arm''s length', N'Behind them', N'In front of them', N'Several steps away', 2),
    (N'Choking Knowledge Quiz', N'Helping a choking adult', N'Ten questions on coughing, back blows, abdominal thrusts and emergency action.', 7, N'Where should you position your fist for an abdominal thrust?', N'Above the navel', N'Against the shoulder blade', N'Across the throat', N'On the top of the head', 1),
    (N'Choking Knowledge Quiz', N'Helping a choking adult', N'Ten questions on coughing, back blows, abdominal thrusts and emergency action.', 8, N'In which direction does the lesson say to pull for abdominal thrusts?', N'Outwards and downwards', N'Straight backwards only', N'Inwards and upwards', N'Sideways only', 3),
    (N'Choking Knowledge Quiz', N'Helping a choking adult', N'Ten questions on coughing, back blows, abdominal thrusts and emergency action.', 9, N'If the choking blockage continues, which sequence does the lesson say to alternate?', N'Ten breaths and ten coughs', N'One back blow and one thrust', N'Twenty compressions and one cough', N'Five back blows and five abdominal thrusts', 4),
    (N'Choking Knowledge Quiz', N'Helping a choking adult', N'Ten questions on coughing, back blows, abdominal thrusts and emergency action.', 10, N'What should you do if a choking person becomes unresponsive?', N'Try to make them drink water', N'Start CPR', N'Keep them standing upright', N'Wait for them to start coughing', 2),
    (N'CPR Knowledge Quiz', N'Hands-only CPR for an adult', N'Ten questions on hands-only adult CPR based on the ReadyAid lesson.', 1, N'What should you check before starting to help an adult who may need CPR?', N'Whether they can walk', N'That the area is safe and the person responds', N'Whether they are wearing a watch', N'Whether they have eaten recently', 2),
    (N'CPR Knowledge Quiz', N'Hands-only CPR for an adult', N'Ten questions on hands-only adult CPR based on the ReadyAid lesson.', 2, N'Which emergency number does the CPR lesson give for Malaysia?', N'1122', N'9110', N'101', N'999', 4),
    (N'CPR Knowledge Quiz', N'Hands-only CPR for an adult', N'Ten questions on hands-only adult CPR based on the ReadyAid lesson.', 3, N'What should you do with your phone when calling emergency services while starting CPR?', N'Put it on speaker', N'Turn it off', N'Leave it in another room', N'Only send a text message', 1),
    (N'CPR Knowledge Quiz', N'Hands-only CPR for an adult', N'Ten questions on hands-only adult CPR based on the ReadyAid lesson.', 4, N'When does the lesson say to begin chest compressions?', N'Whenever someone has a small cut', N'When the person is able to speak clearly', N'When the person is not breathing normally', N'Whenever someone feels tired', 3),
    (N'CPR Knowledge Quiz', N'Hands-only CPR for an adult', N'Ten questions on hands-only adult CPR based on the ReadyAid lesson.', 5, N'Where should you kneel before giving chest compressions?', N'At a distance from the person', N'Beside the person', N'Behind a chair', N'At the person''s feet only', 2),
    (N'CPR Knowledge Quiz', N'Hands-only CPR for an adult', N'Ten questions on hands-only adult CPR based on the ReadyAid lesson.', 6, N'Where should your hands be placed for hands-only CPR?', N'On the abdomen', N'On the neck', N'On the person''s shoulders', N'Heel of one hand on the centre of the chest, other hand on top', 4),
    (N'CPR Knowledge Quiz', N'Hands-only CPR for an adult', N'Ten questions on hands-only adult CPR based on the ReadyAid lesson.', 7, N'About how far down should you press the chest during adult CPR in this lesson?', N'5 to 6 cm', N'1 to 2 cm', N'10 to 12 cm', N'Less than 1 cm', 1),
    (N'CPR Knowledge Quiz', N'Hands-only CPR for an adult', N'Ten questions on hands-only adult CPR based on the ReadyAid lesson.', 8, N'What compression rate does the lesson recommend for an adult?', N'40 to 60 per minute', N'60 to 80 per minute', N'100 to 120 per minute', N'150 to 180 per minute', 3),
    (N'CPR Knowledge Quiz', N'Hands-only CPR for an adult', N'Ten questions on hands-only adult CPR based on the ReadyAid lesson.', 9, N'What should happen to the chest between compressions?', N'Keep it pressed down constantly', N'Let it rise fully', N'Hold it down for 10 seconds', N'Move the person into a chair', 2),
    (N'CPR Knowledge Quiz', N'Hands-only CPR for an adult', N'Ten questions on hands-only adult CPR based on the ReadyAid lesson.', 10, N'When should you stop CPR according to the lesson?', N'After exactly one minute', N'When the phone call ends', N'When someone walks past', N'When help arrives, normal breathing returns, or you cannot continue from tiredness', 4);

IF EXISTS (SELECT 1 FROM (SELECT DISTINCT LessonTitle FROM @Items) AS i
           WHERE NOT EXISTS (SELECT 1 FROM dbo.Lessons l WHERE l.Title = i.LessonTitle))
    THROW 51000, 'A required ReadyAid lesson was not found. Check lesson titles before running.', 1;

IF EXISTS (SELECT 1 FROM dbo.Quizzes q INNER JOIN (SELECT DISTINCT QuizTitle FROM @Items) i
            ON q.Title = i.QuizTitle GROUP BY q.Title HAVING COUNT(*) > 1)
    THROW 51001, 'A target quiz title exists more than once. Resolve duplicates before running.', 1;

BEGIN TRY
    BEGIN TRANSACTION;

    INSERT INTO dbo.Quizzes (Title, Description, LessonId, IsPublished)
    SELECT DISTINCT i.QuizTitle, i.QuizDescription, l.LessonId, 1
    FROM @Items i
    INNER JOIN dbo.Lessons l ON l.Title = i.LessonTitle
    WHERE NOT EXISTS (SELECT 1 FROM dbo.Quizzes q WHERE q.Title = i.QuizTitle);

    INSERT INTO dbo.QuizQuestions (QuizId, QuestionText)
    SELECT q.QuizId, i.QuestionText
    FROM @Items i
    INNER JOIN dbo.Quizzes q ON q.Title = i.QuizTitle
    WHERE NOT EXISTS (SELECT 1 FROM dbo.QuizQuestions x
                      WHERE x.QuizId = q.QuizId AND x.QuestionText = i.QuestionText);

    INSERT INTO dbo.QuizOptions (QuestionId, OptionText, IsCorrect)
    SELECT question.QuestionId, opts.OptionText,
           CAST(CASE WHEN opts.OptionNo = i.CorrectOption THEN 1 ELSE 0 END AS BIT)
    FROM @Items i
    INNER JOIN dbo.Quizzes q ON q.Title = i.QuizTitle
    INNER JOIN dbo.QuizQuestions question ON question.QuizId = q.QuizId
                                       AND question.QuestionText = i.QuestionText
    CROSS APPLY (VALUES (1,i.Option1), (2,i.Option2), (3,i.Option3), (4,i.Option4)) opts(OptionNo, OptionText)
    WHERE NOT EXISTS (SELECT 1 FROM dbo.QuizOptions existing
                      WHERE existing.QuestionId = question.QuestionId AND existing.OptionText = opts.OptionText);

    IF EXISTS (SELECT 1 FROM (SELECT DISTINCT QuizTitle FROM @Items) t
        INNER JOIN dbo.Quizzes q ON q.Title = t.QuizTitle
        WHERE (SELECT COUNT(*) FROM dbo.QuizQuestions z WHERE z.QuizId=q.QuizId) <> 10)
        THROW 51002, 'One of the six quizzes does not have exactly 10 questions.', 1;

    IF EXISTS (SELECT 1 FROM dbo.Quizzes q
        INNER JOIN (SELECT DISTINCT QuizTitle FROM @Items) t ON t.QuizTitle=q.Title
        INNER JOIN dbo.QuizQuestions quest ON quest.QuizId=q.QuizId
        WHERE (SELECT COUNT(*) FROM dbo.QuizOptions op WHERE op.QuestionId=quest.QuestionId) <> 4
           OR (SELECT COUNT(*) FROM dbo.QuizOptions op WHERE op.QuestionId=quest.QuestionId AND op.IsCorrect=1) <> 1)
        THROW 51003, 'A question must have exactly four options and one correct answer.', 1;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;

SELECT q.QuizId, q.Title, l.Title AS RelatedLesson, q.IsPublished,
       COUNT(DISTINCT quest.QuestionId) AS Questions,
       COUNT(op.OptionId) AS Options,
       SUM(CASE WHEN op.IsCorrect=1 THEN 1 ELSE 0 END) AS CorrectOptions
FROM dbo.Quizzes q
INNER JOIN (SELECT DISTINCT QuizTitle FROM @Items) i ON i.QuizTitle=q.Title
LEFT JOIN dbo.Lessons l ON l.LessonId=q.LessonId
LEFT JOIN dbo.QuizQuestions quest ON quest.QuizId=q.QuizId
LEFT JOIN dbo.QuizOptions op ON op.QuestionId=quest.QuestionId
GROUP BY q.QuizId, q.Title, l.Title, q.IsPublished
ORDER BY q.Title;

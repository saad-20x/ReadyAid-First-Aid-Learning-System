IF NOT EXISTS (SELECT 1 FROM dbo.Topics WHERE Name=N'Bleeding and cuts') INSERT INTO dbo.Topics(Name,Description) VALUES(N'Bleeding and cuts',N'How to control bleeding and care for small wounds.');
IF NOT EXISTS (SELECT 1 FROM dbo.Topics WHERE Name=N'Minor burns') INSERT INTO dbo.Topics(Name,Description) VALUES(N'Minor burns',N'Cooling and covering small burns.');
IF NOT EXISTS (SELECT 1 FROM dbo.Topics WHERE Name=N'Fractures') INSERT INTO dbo.Topics(Name,Description) VALUES(N'Fractures',N'Keeping a suspected broken bone still until help arrives.');
IF NOT EXISTS (SELECT 1 FROM dbo.Topics WHERE Name=N'Sudden loss of consciousness') INSERT INTO dbo.Topics(Name,Description) VALUES(N'Sudden loss of consciousness',N'Checking a person who has collapsed.');
IF NOT EXISTS (SELECT 1 FROM dbo.Topics WHERE Name=N'Choking') INSERT INTO dbo.Topics(Name,Description) VALUES(N'Choking',N'Back blows and abdominal thrusts for adults.');
IF NOT EXISTS (SELECT 1 FROM dbo.Topics WHERE Name=N'CPR') INSERT INTO dbo.Topics(Name,Description) VALUES(N'CPR',N'Hands-only chest compressions for an adult who is not breathing.');
IF NOT EXISTS (SELECT 1 FROM dbo.Lessons WHERE Title=N'Controlling bleeding from a cut') INSERT INTO dbo.Lessons(TopicId,Title,Summary,Content,IsPublic,HasCprTimer,DateAdded) VALUES((SELECT TOP 1 TopicId FROM dbo.Topics WHERE Name=N'Bleeding and cuts'),N'Controlling bleeding from a cut',N'Firm, steady pressure is the first thing to do.',N'Wash your hands or put on gloves if you have them.
Press firmly on the wound with a clean cloth or gauze.
Keep pressing without lifting to check. Do not remove the cloth if it soaks through; add another on top.
If it is a limb and there is no broken bone, raise it above heart level.
Once bleeding slows, secure the cloth with a bandage.
Call emergency services if bleeding is heavy, does not stop after 10 minutes, or the person feels faint.',1,0,SYSUTCDATETIME());
IF NOT EXISTS (SELECT 1 FROM dbo.Lessons WHERE Title=N'Stopping a nosebleed') INSERT INTO dbo.Lessons(TopicId,Title,Summary,Content,IsPublic,HasCprTimer,DateAdded) VALUES((SELECT TOP 1 TopicId FROM dbo.Topics WHERE Name=N'Bleeding and cuts'),N'Stopping a nosebleed',N'Lean forward and pinch. Do not tilt the head back.',N'Sit the person upright and lean them slightly forward.
Pinch the soft part of the nose, just below the bony bridge.
Hold for 10 minutes without letting go to check.
Breathe through the mouth and spit out any blood.
Seek medical help if bleeding lasts over 20 minutes or follows a head injury.',0,0,SYSUTCDATETIME());
IF NOT EXISTS (SELECT 1 FROM dbo.Lessons WHERE Title=N'Treating a minor burn') INSERT INTO dbo.Lessons(TopicId,Title,Summary,Content,IsPublic,HasCprTimer,DateAdded) VALUES((SELECT TOP 1 TopicId FROM dbo.Topics WHERE Name=N'Minor burns'),N'Treating a minor burn',N'Cool it with running water for 20 minutes.',N'Move the person away from the heat source.
Cool the burn under cool running water for at least 20 minutes.
Remove rings or tight items near the burn before it swells, unless they are stuck to the skin.
Cover loosely with cling film or a clean non-fluffy dressing.
Do not use ice, butter, creams or burst blisters.
Get medical help for large burns, burns on the face, hands or genitals, or if you are unsure.',1,0,SYSUTCDATETIME());
IF NOT EXISTS (SELECT 1 FROM dbo.Lessons WHERE Title=N'Caring for a suspected fracture') INSERT INTO dbo.Lessons(TopicId,Title,Summary,Content,IsPublic,HasCprTimer,DateAdded) VALUES((SELECT TOP 1 TopicId FROM dbo.Topics WHERE Name=N'Fractures'),N'Caring for a suspected fracture',N'Keep the injured part still and get help.',N'Help the person stay still and in the position that is most comfortable.
Do not try to straighten the limb or push a bone back in.
Support the injured part with padding or rolled clothing.
Cover any open wound with a clean dressing without pressing on the bone.
Call emergency services, and watch for shock: pale, clammy skin or a fast pulse.',0,0,SYSUTCDATETIME());
IF NOT EXISTS (SELECT 1 FROM dbo.Lessons WHERE Title=N'A person who has collapsed') INSERT INTO dbo.Lessons(TopicId,Title,Summary,Content,IsPublic,HasCprTimer,DateAdded) VALUES((SELECT TOP 1 TopicId FROM dbo.Topics WHERE Name=N'Sudden loss of consciousness'),N'A person who has collapsed',N'Check response and breathing, then get help.',N'Check the area is safe, then tap the person''s shoulders and ask loudly, ''Can you hear me?''
If they do not respond, shout for help and call emergency services.
Open the airway by tilting the head back gently and lifting the chin.
Look, listen and feel for normal breathing for up to 10 seconds.
If they are breathing, roll them onto their side (recovery position) and stay with them.
If they are not breathing normally, start CPR.',0,0,SYSUTCDATETIME());
IF NOT EXISTS (SELECT 1 FROM dbo.Lessons WHERE Title=N'Helping a choking adult') INSERT INTO dbo.Lessons(TopicId,Title,Summary,Content,IsPublic,HasCprTimer,DateAdded) VALUES((SELECT TOP 1 TopicId FROM dbo.Topics WHERE Name=N'Choking'),N'Helping a choking adult',N'Encourage coughing, then back blows and abdominal thrusts.',N'If the person can cough, speak or breathe, encourage them to keep coughing.
If they cannot, lean them forward and give up to 5 firm back blows between the shoulder blades.
If that fails, give up to 5 abdominal thrusts: stand behind them, fist above the navel, pull sharply inwards and upwards.
Alternate 5 back blows and 5 thrusts.
Call emergency services if the blockage does not clear.
If the person becomes unresponsive, start CPR.',1,0,SYSUTCDATETIME());
IF NOT EXISTS (SELECT 1 FROM dbo.Lessons WHERE Title=N'Hands-only CPR for an adult') INSERT INTO dbo.Lessons(TopicId,Title,Summary,Content,IsPublic,HasCprTimer,DateAdded) VALUES((SELECT TOP 1 TopicId FROM dbo.Topics WHERE Name=N'CPR'),N'Hands-only CPR for an adult',N'Push hard and fast in the centre of the chest.',N'Check the area is safe and check for a response.
Shout for help and call emergency services (999 in Malaysia). Put the phone on speaker.
If the person is not breathing normally, kneel beside them and place the heel of one hand on the centre of the chest, the other hand on top.
Push down hard, about 5 to 6 cm, at a steady rate of 100 to 120 compressions a minute. Use the timer on this page to keep the pace.
Let the chest rise fully between compressions.
Keep going until help arrives, the person starts to breathe normally, or you are too tired to continue.',1,1,SYSUTCDATETIME());

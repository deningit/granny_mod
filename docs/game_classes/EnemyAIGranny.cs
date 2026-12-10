using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using UnityEngine;
using UnityEngine.AI;

namespace Il2Cpp
{
	// Token: 0x02000042 RID: 66
	[Serializable]
	public class EnemyAIGranny : MonoBehaviour
	{
		// Token: 0x0600042D RID: 1069 RVA: 0x00033F9C File Offset: 0x0003219C
		// Note: this type is marked as 'beforefieldinit'.
		static EnemyAIGranny()
		{
			Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "EnemyAIGranny");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr);
			EnemyAIGranny.NativeFieldInfoPtr_boneController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "boneController");
			EnemyAIGranny.NativeFieldInfoPtr_myTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "myTransform");
			EnemyAIGranny.NativeFieldInfoPtr_grannyEye = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "grannyEye");
			EnemyAIGranny.NativeFieldInfoPtr_grannyLock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "grannyLock");
			EnemyAIGranny.NativeFieldInfoPtr_target = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "target");
			EnemyAIGranny.NativeFieldInfoPtr_bedtargetTemp1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "bedtargetTemp1");
			EnemyAIGranny.NativeFieldInfoPtr_bedtargetTemp2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "bedtargetTemp2");
			EnemyAIGranny.NativeFieldInfoPtr_bedtargetTemp3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "bedtargetTemp3");
			EnemyAIGranny.NativeFieldInfoPtr_coffintargetTemp4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "coffintargetTemp4");
			EnemyAIGranny.NativeFieldInfoPtr_coffintargetTempBY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "coffintargetTempBY");
			EnemyAIGranny.NativeFieldInfoPtr_cartargetTemp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "cartargetTemp");
			EnemyAIGranny.NativeFieldInfoPtr_bedCam1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "bedCam1");
			EnemyAIGranny.NativeFieldInfoPtr_bedCam2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "bedCam2");
			EnemyAIGranny.NativeFieldInfoPtr_bedCam3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "bedCam3");
			EnemyAIGranny.NativeFieldInfoPtr_coffinHead1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "coffinHead1");
			EnemyAIGranny.NativeFieldInfoPtr_coffinHead2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "coffinHead2");
			EnemyAIGranny.NativeFieldInfoPtr_carHead = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "carHead");
			EnemyAIGranny.NativeFieldInfoPtr_walkSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "walkSpeed");
			EnemyAIGranny.NativeFieldInfoPtr_walkAnimSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "walkAnimSpeed");
			EnemyAIGranny.NativeFieldInfoPtr_grannysFollowSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "grannysFollowSpeed");
			EnemyAIGranny.NativeFieldInfoPtr_grannysAnimFollowSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "grannysAnimFollowSpeed");
			EnemyAIGranny.NativeFieldInfoPtr_hidingUnderBed1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "hidingUnderBed1");
			EnemyAIGranny.NativeFieldInfoPtr_hidingUnderBed2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "hidingUnderBed2");
			EnemyAIGranny.NativeFieldInfoPtr_hidingUnderBed3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "hidingUnderBed3");
			EnemyAIGranny.NativeFieldInfoPtr_hidingInCoffin4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "hidingInCoffin4");
			EnemyAIGranny.NativeFieldInfoPtr_hidingInCoffinBY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "hidingInCoffinBY");
			EnemyAIGranny.NativeFieldInfoPtr_hidingInCar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "hidingInCar");
			EnemyAIGranny.NativeFieldInfoPtr_playerHiding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "playerHiding");
			EnemyAIGranny.NativeFieldInfoPtr_playerInHole = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "playerInHole");
			EnemyAIGranny.NativeFieldInfoPtr_grannyInBastu = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "grannyInBastu");
			EnemyAIGranny.NativeFieldInfoPtr_bastuswitchOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "bastuswitchOn");
			EnemyAIGranny.NativeFieldInfoPtr_bastuBomNere = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "bastuBomNere");
			EnemyAIGranny.NativeFieldInfoPtr_bastuTimeOff = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "bastuTimeOff");
			EnemyAIGranny.NativeFieldInfoPtr_bastuTimer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "bastuTimer");
			EnemyAIGranny.NativeFieldInfoPtr_bastuDoorTimer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "bastuDoorTimer");
			EnemyAIGranny.NativeFieldInfoPtr_bastuDoor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "bastuDoor");
			EnemyAIGranny.NativeFieldInfoPtr_bastuDoorCarv = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "bastuDoorCarv");
			EnemyAIGranny.NativeFieldInfoPtr_bastuBom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "bastuBom");
			EnemyAIGranny.NativeFieldInfoPtr_StartbastuSafeTimer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "StartbastuSafeTimer");
			EnemyAIGranny.NativeFieldInfoPtr_bastuSafeTimer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "bastuSafeTimer");
			EnemyAIGranny.NativeFieldInfoPtr_player = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "player");
			EnemyAIGranny.NativeFieldInfoPtr_Player = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "Player");
			EnemyAIGranny.NativeFieldInfoPtr_playerPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "playerPos");
			EnemyAIGranny.NativeFieldInfoPtr_navComponent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "navComponent");
			EnemyAIGranny.NativeFieldInfoPtr_number = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "number");
			EnemyAIGranny.NativeFieldInfoPtr_speed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "speed");
			EnemyAIGranny.NativeFieldInfoPtr_nav1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "nav1");
			EnemyAIGranny.NativeFieldInfoPtr_nav2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "nav2");
			EnemyAIGranny.NativeFieldInfoPtr_nav3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "nav3");
			EnemyAIGranny.NativeFieldInfoPtr_nav4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "nav4");
			EnemyAIGranny.NativeFieldInfoPtr_nav5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "nav5");
			EnemyAIGranny.NativeFieldInfoPtr_nav6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "nav6");
			EnemyAIGranny.NativeFieldInfoPtr_nav7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "nav7");
			EnemyAIGranny.NativeFieldInfoPtr_nav8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "nav8");
			EnemyAIGranny.NativeFieldInfoPtr_nav9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "nav9");
			EnemyAIGranny.NativeFieldInfoPtr_nav10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "nav10");
			EnemyAIGranny.NativeFieldInfoPtr_nav11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "nav11");
			EnemyAIGranny.NativeFieldInfoPtr_nav12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "nav12");
			EnemyAIGranny.NativeFieldInfoPtr_nav13 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "nav13");
			EnemyAIGranny.NativeFieldInfoPtr_nav14 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "nav14");
			EnemyAIGranny.NativeFieldInfoPtr_nav15 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "nav15");
			EnemyAIGranny.NativeFieldInfoPtr_nav16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "nav16");
			EnemyAIGranny.NativeFieldInfoPtr_seePlayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "seePlayer");
			EnemyAIGranny.NativeFieldInfoPtr_seePlayerTimer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "seePlayerTimer");
			EnemyAIGranny.NativeFieldInfoPtr_offScreenDot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "offScreenDot");
			EnemyAIGranny.NativeFieldInfoPtr_waypointStop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "waypointStop");
			EnemyAIGranny.NativeFieldInfoPtr_waypointStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "waypointStart");
			EnemyAIGranny.NativeFieldInfoPtr_distanceWaypoint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "distanceWaypoint");
			EnemyAIGranny.NativeFieldInfoPtr_distance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "distance");
			EnemyAIGranny.NativeFieldInfoPtr_attackDistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "attackDistance");
			EnemyAIGranny.NativeFieldInfoPtr_waypointWaitTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "waypointWaitTime");
			EnemyAIGranny.NativeFieldInfoPtr_timerOnOff = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "timerOnOff");
			EnemyAIGranny.NativeFieldInfoPtr_timer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "timer");
			EnemyAIGranny.NativeFieldInfoPtr_timerSee = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "timerSee");
			EnemyAIGranny.NativeFieldInfoPtr_timerSearch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "timerSearch");
			EnemyAIGranny.NativeFieldInfoPtr_timerBed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "timerBed");
			EnemyAIGranny.NativeFieldInfoPtr_safeTimer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "safeTimer");
			EnemyAIGranny.NativeFieldInfoPtr_safeTimerStandStill = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "safeTimerStandStill");
			EnemyAIGranny.NativeFieldInfoPtr_resetSafeTimer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "resetSafeTimer");
			EnemyAIGranny.NativeFieldInfoPtr_startTimerSearch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "startTimerSearch");
			EnemyAIGranny.NativeFieldInfoPtr_GrannySearching = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "GrannySearching");
			EnemyAIGranny.NativeFieldInfoPtr_GrannySearch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "GrannySearch");
			EnemyAIGranny.NativeFieldInfoPtr_GrannyMoving = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "GrannyMoving");
			EnemyAIGranny.NativeFieldInfoPtr_attackingPlayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "attackingPlayer");
			EnemyAIGranny.NativeFieldInfoPtr_huntPlayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "huntPlayer");
			EnemyAIGranny.NativeFieldInfoPtr_grannyIsFollow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "grannyIsFollow");
			EnemyAIGranny.NativeFieldInfoPtr_animationHolder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "animationHolder");
			EnemyAIGranny.NativeFieldInfoPtr_startWalk = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "startWalk");
			EnemyAIGranny.NativeFieldInfoPtr_stopWalk = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "stopWalk");
			EnemyAIGranny.NativeFieldInfoPtr_startAttack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "startAttack");
			EnemyAIGranny.NativeFieldInfoPtr_grannyHearPlayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "grannyHearPlayer");
			EnemyAIGranny.NativeFieldInfoPtr_grannyHearObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "grannyHearObject");
			EnemyAIGranny.NativeFieldInfoPtr_playerHidingUnderBed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "playerHidingUnderBed");
			EnemyAIGranny.NativeFieldInfoPtr_playerHidingInCoffin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "playerHidingInCoffin");
			EnemyAIGranny.NativeFieldInfoPtr_playerHidingInCoffinBackyard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "playerHidingInCoffinBackyard");
			EnemyAIGranny.NativeFieldInfoPtr_playerHidingInCar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "playerHidingInCar");
			EnemyAIGranny.NativeFieldInfoPtr_grannyStandBesideCar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "grannyStandBesideCar");
			EnemyAIGranny.NativeFieldInfoPtr_grannyLookUnderBed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "grannyLookUnderBed");
			EnemyAIGranny.NativeFieldInfoPtr_allBedButtons = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "allBedButtons");
			EnemyAIGranny.NativeFieldInfoPtr_playerGetCaught = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "playerGetCaught");
			EnemyAIGranny.NativeFieldInfoPtr_PlayerEscaped = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "PlayerEscaped");
			EnemyAIGranny.NativeFieldInfoPtr_PlayerDead = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "PlayerDead");
			EnemyAIGranny.NativeFieldInfoPtr_checkInstansName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "checkInstansName");
			EnemyAIGranny.NativeFieldInfoPtr_playerFallDeath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "playerFallDeath");
			EnemyAIGranny.NativeFieldInfoPtr_dontHitPlayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "dontHitPlayer");
			EnemyAIGranny.NativeFieldInfoPtr_doorRay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "doorRay");
			EnemyAIGranny.NativeFieldInfoPtr_checkGround = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "checkGround");
			EnemyAIGranny.NativeFieldInfoPtr_seeClosedDoorTimer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "seeClosedDoorTimer");
			EnemyAIGranny.NativeFieldInfoPtr_grannySeeDoor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "grannySeeDoor");
			EnemyAIGranny.NativeFieldInfoPtr_grannySeeLockedDoor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "grannySeeLockedDoor");
			EnemyAIGranny.NativeFieldInfoPtr_stopSeeLockedDoor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "stopSeeLockedDoor");
			EnemyAIGranny.NativeFieldInfoPtr_grannyNOTSeeDoor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "grannyNOTSeeDoor");
			EnemyAIGranny.NativeFieldInfoPtr_gameController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "gameController");
			EnemyAIGranny.NativeFieldInfoPtr_playerCaughtLastTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "playerCaughtLastTime");
			EnemyAIGranny.NativeFieldInfoPtr_playerHukaKnapp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "playerHukaKnapp");
			EnemyAIGranny.NativeFieldInfoPtr_playerHukaKnappParent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "playerHukaKnappParent");
			EnemyAIGranny.NativeFieldInfoPtr_optionButton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "optionButton");
			EnemyAIGranny.NativeFieldInfoPtr_PlayerCoffinPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "PlayerCoffinPos");
			EnemyAIGranny.NativeFieldInfoPtr_PlayerCoffinBYPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "PlayerCoffinBYPos");
			EnemyAIGranny.NativeFieldInfoPtr_PlayerCarPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "PlayerCarPos");
			EnemyAIGranny.NativeFieldInfoPtr_coffinLock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "coffinLock");
			EnemyAIGranny.NativeFieldInfoPtr_coffinLockBY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "coffinLockBY");
			EnemyAIGranny.NativeFieldInfoPtr_Spider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "Spider");
			EnemyAIGranny.NativeFieldInfoPtr_bearTrap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "bearTrap");
			EnemyAIGranny.NativeFieldInfoPtr_bearTrapOrganic = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "bearTrapOrganic");
			EnemyAIGranny.NativeFieldInfoPtr_bearTrapSP = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "bearTrapSP");
			EnemyAIGranny.NativeFieldInfoPtr_droppingBeartrap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "droppingBeartrap");
			EnemyAIGranny.NativeFieldInfoPtr_soundPlaying = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "soundPlaying");
			EnemyAIGranny.NativeFieldInfoPtr_soundHolder1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "soundHolder1");
			EnemyAIGranny.NativeFieldInfoPtr_soundHolder2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "soundHolder2");
			EnemyAIGranny.NativeFieldInfoPtr_soundHolder3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "soundHolder3");
			EnemyAIGranny.NativeFieldInfoPtr_playerSounds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "playerSounds");
			EnemyAIGranny.NativeFieldInfoPtr_grannySounds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "grannySounds");
			EnemyAIGranny.NativeFieldInfoPtr_NPoints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "NPoints");
			EnemyAIGranny.NativeFieldInfoPtr_seeStairs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "seeStairs");
			EnemyAIGranny.NativeFieldInfoPtr_hitByArrow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "hitByArrow");
			EnemyAIGranny.NativeFieldInfoPtr_hitByGun = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "hitByGun");
			EnemyAIGranny.NativeFieldInfoPtr_hitByCar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "hitByCar");
			EnemyAIGranny.NativeFieldInfoPtr_hitByPepper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "hitByPepper");
			EnemyAIGranny.NativeFieldInfoPtr_hitByPepperStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "hitByPepperStart");
			EnemyAIGranny.NativeFieldInfoPtr_freeze = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "freeze");
			EnemyAIGranny.NativeFieldInfoPtr_bastuKilled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "bastuKilled");
			EnemyAIGranny.NativeFieldInfoPtr_ragdollSpawn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "ragdollSpawn");
			EnemyAIGranny.NativeFieldInfoPtr_grannyRagdoll = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "grannyRagdoll");
			EnemyAIGranny.NativeFieldInfoPtr_grannyForceRagdoll = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "grannyForceRagdoll");
			EnemyAIGranny.NativeFieldInfoPtr_grannyFreezedoll = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "grannyFreezedoll");
			EnemyAIGranny.NativeFieldInfoPtr_grannyDisaper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "grannyDisaper");
			EnemyAIGranny.NativeFieldInfoPtr_grannyGoneNormalText1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "grannyGoneNormalText1");
			EnemyAIGranny.NativeFieldInfoPtr_grannyGoneEasyText1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "grannyGoneEasyText1");
			EnemyAIGranny.NativeFieldInfoPtr_grannyGoneHardText1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "grannyGoneHardText1");
			EnemyAIGranny.NativeFieldInfoPtr_grannyGoneExtremeText1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "grannyGoneExtremeText1");
			EnemyAIGranny.NativeFieldInfoPtr_grannyGoneEasyShotText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "grannyGoneEasyShotText");
			EnemyAIGranny.NativeFieldInfoPtr_grannyGoneNormalShotText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "grannyGoneNormalShotText");
			EnemyAIGranny.NativeFieldInfoPtr_grannyGoneHardShotText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "grannyGoneHardShotText");
			EnemyAIGranny.NativeFieldInfoPtr_grannyGoneExtremeShotText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "grannyGoneExtremeShotText");
			EnemyAIGranny.NativeFieldInfoPtr_grannysVarSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "grannysVarSpeed");
			EnemyAIGranny.NativeFieldInfoPtr_grannysAnimSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "grannysAnimSpeed");
			EnemyAIGranny.NativeFieldInfoPtr_turnFacePlayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "turnFacePlayer");
			EnemyAIGranny.NativeFieldInfoPtr_playerInPrison = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "playerInPrison");
			EnemyAIGranny.NativeFieldInfoPtr_prisondoorClosed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "prisondoorClosed");
			EnemyAIGranny.NativeFieldInfoPtr_playerNearGranny = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "playerNearGranny");
			EnemyAIGranny.NativeFieldInfoPtr_GrannyGonnaSmack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "GrannyGonnaSmack");
			EnemyAIGranny.NativeFieldInfoPtr_playerHaveTeddy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "playerHaveTeddy");
			EnemyAIGranny.NativeFieldInfoPtr_spiderIsDead = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "spiderIsDead");
			EnemyAIGranny.NativeFieldInfoPtr_playerStartCar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "playerStartCar");
			EnemyAIGranny.NativeFieldInfoPtr_grannyEyeColorTimerOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "grannyEyeColorTimerOn");
			EnemyAIGranny.NativeFieldInfoPtr_grannyEyeColorTimer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "grannyEyeColorTimer");
			EnemyAIGranny.NativeFieldInfoPtr_blindTimer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "blindTimer");
			EnemyAIGranny.NativeFieldInfoPtr_grannyPepperReact = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "grannyPepperReact");
			EnemyAIGranny.NativeFieldInfoPtr_grannyEyeColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "grannyEyeColor");
			EnemyAIGranny.NativeFieldInfoPtr_teddyMusicHolder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "teddyMusicHolder");
			EnemyAIGranny.NativeFieldInfoPtr_GrannyHuntMusicHolderNightmare = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "GrannyHuntMusicHolderNightmare");
			EnemyAIGranny.NativeFieldInfoPtr_GrannyHuntMusicHolder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "GrannyHuntMusicHolder");
			EnemyAIGranny.NativeFieldInfoPtr_startCarButton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "startCarButton");
			EnemyAIGranny.NativeFieldInfoPtr_forwardButton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "forwardButton");
			EnemyAIGranny.NativeFieldInfoPtr_reverseButton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "reverseButton");
			EnemyAIGranny.NativeFieldInfoPtr_engineOnSound = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "engineOnSound");
			EnemyAIGranny.NativeFieldInfoPtr_engineOffSound = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "engineOffSound");
			EnemyAIGranny.NativeFieldInfoPtr_engineStartSound = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "engineStartSound");
			EnemyAIGranny.NativeFieldInfoPtr_ObjectHolder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "ObjectHolder");
			EnemyAIGranny.NativeFieldInfoPtr_grannyCloseTrigger = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "grannyCloseTrigger");
			EnemyAIGranny.NativeFieldInfoPtr_howLongFollow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "howLongFollow");
			EnemyAIGranny.NativeFieldInfoPtr_beforeHitTimer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "beforeHitTimer");
			EnemyAIGranny.NativeFieldInfoPtr_playerStandBed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "playerStandBed");
			EnemyAIGranny.NativeFieldInfoPtr_grannySkrattarPlayed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "grannySkrattarPlayed");
			EnemyAIGranny.NativeFieldInfoPtr_momSpiderHead = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "momSpiderHead");
			EnemyAIGranny.NativeMethodInfoPtr_Start_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, 100663675);
			EnemyAIGranny.NativeMethodInfoPtr_FixedUpdate_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, 100663676);
			EnemyAIGranny.NativeMethodInfoPtr_grannyHitByPepper_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, 100663677);
			EnemyAIGranny.NativeMethodInfoPtr_pepperAnimDone_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, 100663678);
			EnemyAIGranny.NativeMethodInfoPtr_grannyHitByArrow_Public_Virtual_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, 100663679);
			EnemyAIGranny.NativeMethodInfoPtr_grannyHitByCar_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, 100663680);
			EnemyAIGranny.NativeMethodInfoPtr_grannyHitByGun_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, 100663681);
			EnemyAIGranny.NativeMethodInfoPtr_grannyFreeze_Public_Virtual_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, 100663682);
			EnemyAIGranny.NativeMethodInfoPtr_dropBearTrap_Public_Virtual_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, 100663683);
			EnemyAIGranny.NativeMethodInfoPtr_OnTriggerStay_Public_Virtual_New_Void_Collider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, 100663684);
			EnemyAIGranny.NativeMethodInfoPtr_OnTriggerExit_Public_Virtual_New_Void_Collider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, 100663685);
			EnemyAIGranny.NativeMethodInfoPtr_GrannyDecisions_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, 100663686);
			EnemyAIGranny.NativeMethodInfoPtr_facePlayer_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, 100663687);
			EnemyAIGranny.NativeMethodInfoPtr_facePlayerBed_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, 100663688);
			EnemyAIGranny.NativeMethodInfoPtr_Playercaught_Public_Virtual_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, 100663689);
			EnemyAIGranny.NativeMethodInfoPtr_followPlayer_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, 100663690);
			EnemyAIGranny.NativeMethodInfoPtr_newNav_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, 100663691);
			EnemyAIGranny.NativeMethodInfoPtr_disableHeadFollow_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, 100663692);
			EnemyAIGranny.NativeMethodInfoPtr_resetLockedDoorSee_Public_Virtual_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, 100663693);
			EnemyAIGranny.NativeMethodInfoPtr_cleaning_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, 100663694);
			EnemyAIGranny.NativeMethodInfoPtr_disableOnlyHeadFollow_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, 100663695);
			EnemyAIGranny.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, 100663696);
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x0003500C File Offset: 0x0003320C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 25358, XrefRangeEnd = 25511, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EnemyAIGranny.NativeMethodInfoPtr_Start_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x00035048 File Offset: 0x00033248
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 25511, XrefRangeEnd = 26673, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void FixedUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EnemyAIGranny.NativeMethodInfoPtr_FixedUpdate_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x00035084 File Offset: 0x00033284
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 26673, XrefRangeEnd = 26681, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void grannyHitByPepper()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EnemyAIGranny.NativeMethodInfoPtr_grannyHitByPepper_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x000350C0 File Offset: 0x000332C0
		[CallerCount(0)]
		public unsafe virtual void pepperAnimDone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EnemyAIGranny.NativeMethodInfoPtr_pepperAnimDone_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x000350FC File Offset: 0x000332FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 26681, XrefRangeEnd = 26685, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator grannyHitByArrow()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EnemyAIGranny.NativeMethodInfoPtr_grannyHitByArrow_Public_Virtual_New_IEnumerator_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x00035148 File Offset: 0x00033348
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 26685, XrefRangeEnd = 26729, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void grannyHitByCar()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EnemyAIGranny.NativeMethodInfoPtr_grannyHitByCar_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x00035184 File Offset: 0x00033384
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 26729, XrefRangeEnd = 26773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void grannyHitByGun()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EnemyAIGranny.NativeMethodInfoPtr_grannyHitByGun_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x000351C0 File Offset: 0x000333C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 26773, XrefRangeEnd = 26777, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator grannyFreeze()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EnemyAIGranny.NativeMethodInfoPtr_grannyFreeze_Public_Virtual_New_IEnumerator_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x0003520C File Offset: 0x0003340C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 26777, XrefRangeEnd = 26781, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator dropBearTrap()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EnemyAIGranny.NativeMethodInfoPtr_dropBearTrap_Public_Virtual_New_IEnumerator_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x00035258 File Offset: 0x00033458
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 26781, XrefRangeEnd = 26786, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnTriggerStay(Collider other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EnemyAIGranny.NativeMethodInfoPtr_OnTriggerStay_Public_Virtual_New_Void_Collider_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x000352A8 File Offset: 0x000334A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 26786, XrefRangeEnd = 26791, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnTriggerExit(Collider other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EnemyAIGranny.NativeMethodInfoPtr_OnTriggerExit_Public_Virtual_New_Void_Collider_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x000352F8 File Offset: 0x000334F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 26791, XrefRangeEnd = 26795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void GrannyDecisions()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EnemyAIGranny.NativeMethodInfoPtr_GrannyDecisions_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x00035334 File Offset: 0x00033534
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 26795, XrefRangeEnd = 26805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void facePlayer()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EnemyAIGranny.NativeMethodInfoPtr_facePlayer_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x00035370 File Offset: 0x00033570
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 26805, XrefRangeEnd = 26904, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void facePlayerBed()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EnemyAIGranny.NativeMethodInfoPtr_facePlayerBed_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x000353AC File Offset: 0x000335AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 26904, XrefRangeEnd = 26908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator Playercaught()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EnemyAIGranny.NativeMethodInfoPtr_Playercaught_Public_Virtual_New_IEnumerator_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x000353F8 File Offset: 0x000335F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 26908, XrefRangeEnd = 26929, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void followPlayer()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EnemyAIGranny.NativeMethodInfoPtr_followPlayer_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x00035434 File Offset: 0x00033634
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 26929, XrefRangeEnd = 26968, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void newNav()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EnemyAIGranny.NativeMethodInfoPtr_newNav_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x00035470 File Offset: 0x00033670
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 26975, RefRangeEnd = 26978, XrefRangeStart = 26968, XrefRangeEnd = 26975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void disableHeadFollow()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnemyAIGranny.NativeMethodInfoPtr_disableHeadFollow_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x000354A4 File Offset: 0x000336A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 26978, XrefRangeEnd = 26982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator resetLockedDoorSee()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EnemyAIGranny.NativeMethodInfoPtr_resetLockedDoorSee_Public_Virtual_New_IEnumerator_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x000354F0 File Offset: 0x000336F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 26982, XrefRangeEnd = 26996, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void cleaning()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EnemyAIGranny.NativeMethodInfoPtr_cleaning_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x0003552C File Offset: 0x0003372C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 26996, XrefRangeEnd = 27003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void disableOnlyHeadFollow()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnemyAIGranny.NativeMethodInfoPtr_disableOnlyHeadFollow_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x00035560 File Offset: 0x00033760
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 27003, XrefRangeEnd = 27004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EnemyAIGranny()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnemyAIGranny.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x00004901 File Offset: 0x00002B01
		public EnemyAIGranny(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x06000445 RID: 1093 RVA: 0x0003559C File Offset: 0x0003379C
		// (set) Token: 0x06000446 RID: 1094 RVA: 0x0000490A File Offset: 0x00002B0A
		public unsafe GameObject boneController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_boneController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_boneController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x06000447 RID: 1095 RVA: 0x000355CC File Offset: 0x000337CC
		// (set) Token: 0x06000448 RID: 1096 RVA: 0x00004929 File Offset: 0x00002B29
		public unsafe Transform myTransform
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_myTransform);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_myTransform), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000449 RID: 1097 RVA: 0x000355FC File Offset: 0x000337FC
		// (set) Token: 0x0600044A RID: 1098 RVA: 0x00004948 File Offset: 0x00002B48
		public unsafe Transform grannyEye
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyEye);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyEye), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x0600044B RID: 1099 RVA: 0x0003562C File Offset: 0x0003382C
		// (set) Token: 0x0600044C RID: 1100 RVA: 0x00004967 File Offset: 0x00002B67
		public unsafe GameObject grannyLock
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyLock);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyLock), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x0600044D RID: 1101 RVA: 0x0003565C File Offset: 0x0003385C
		// (set) Token: 0x0600044E RID: 1102 RVA: 0x00004986 File Offset: 0x00002B86
		public unsafe Transform target
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_target);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_target), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x0600044F RID: 1103 RVA: 0x0003568C File Offset: 0x0003388C
		// (set) Token: 0x06000450 RID: 1104 RVA: 0x000049A5 File Offset: 0x00002BA5
		public unsafe Transform bedtargetTemp1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_bedtargetTemp1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_bedtargetTemp1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x06000451 RID: 1105 RVA: 0x000356BC File Offset: 0x000338BC
		// (set) Token: 0x06000452 RID: 1106 RVA: 0x000049C4 File Offset: 0x00002BC4
		public unsafe Transform bedtargetTemp2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_bedtargetTemp2);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_bedtargetTemp2), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x06000453 RID: 1107 RVA: 0x000356EC File Offset: 0x000338EC
		// (set) Token: 0x06000454 RID: 1108 RVA: 0x000049E3 File Offset: 0x00002BE3
		public unsafe Transform bedtargetTemp3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_bedtargetTemp3);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_bedtargetTemp3), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x06000455 RID: 1109 RVA: 0x0003571C File Offset: 0x0003391C
		// (set) Token: 0x06000456 RID: 1110 RVA: 0x00004A02 File Offset: 0x00002C02
		public unsafe Transform coffintargetTemp4
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_coffintargetTemp4);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_coffintargetTemp4), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x06000457 RID: 1111 RVA: 0x0003574C File Offset: 0x0003394C
		// (set) Token: 0x06000458 RID: 1112 RVA: 0x00004A21 File Offset: 0x00002C21
		public unsafe Transform coffintargetTempBY
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_coffintargetTempBY);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_coffintargetTempBY), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x06000459 RID: 1113 RVA: 0x0003577C File Offset: 0x0003397C
		// (set) Token: 0x0600045A RID: 1114 RVA: 0x00004A40 File Offset: 0x00002C40
		public unsafe Transform cartargetTemp
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_cartargetTemp);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_cartargetTemp), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x0600045B RID: 1115 RVA: 0x000357AC File Offset: 0x000339AC
		// (set) Token: 0x0600045C RID: 1116 RVA: 0x00004A5F File Offset: 0x00002C5F
		public unsafe GameObject bedCam1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_bedCam1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_bedCam1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x0600045D RID: 1117 RVA: 0x000357DC File Offset: 0x000339DC
		// (set) Token: 0x0600045E RID: 1118 RVA: 0x00004A7E File Offset: 0x00002C7E
		public unsafe GameObject bedCam2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_bedCam2);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_bedCam2), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x0600045F RID: 1119 RVA: 0x0003580C File Offset: 0x00033A0C
		// (set) Token: 0x06000460 RID: 1120 RVA: 0x00004A9D File Offset: 0x00002C9D
		public unsafe GameObject bedCam3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_bedCam3);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_bedCam3), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x06000461 RID: 1121 RVA: 0x0003583C File Offset: 0x00033A3C
		// (set) Token: 0x06000462 RID: 1122 RVA: 0x00004ABC File Offset: 0x00002CBC
		public unsafe GameObject coffinHead1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_coffinHead1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_coffinHead1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x06000463 RID: 1123 RVA: 0x0003586C File Offset: 0x00033A6C
		// (set) Token: 0x06000464 RID: 1124 RVA: 0x00004ADB File Offset: 0x00002CDB
		public unsafe GameObject coffinHead2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_coffinHead2);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_coffinHead2), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x06000465 RID: 1125 RVA: 0x0003589C File Offset: 0x00033A9C
		// (set) Token: 0x06000466 RID: 1126 RVA: 0x00004AFA File Offset: 0x00002CFA
		public unsafe GameObject carHead
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_carHead);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_carHead), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x06000467 RID: 1127 RVA: 0x000358CC File Offset: 0x00033ACC
		// (set) Token: 0x06000468 RID: 1128 RVA: 0x00004B19 File Offset: 0x00002D19
		public unsafe float walkSpeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_walkSpeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_walkSpeed)) = value;
			}
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x06000469 RID: 1129 RVA: 0x000358F4 File Offset: 0x00033AF4
		// (set) Token: 0x0600046A RID: 1130 RVA: 0x00004B34 File Offset: 0x00002D34
		public unsafe float walkAnimSpeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_walkAnimSpeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_walkAnimSpeed)) = value;
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x0600046B RID: 1131 RVA: 0x0003591C File Offset: 0x00033B1C
		// (set) Token: 0x0600046C RID: 1132 RVA: 0x00004B4F File Offset: 0x00002D4F
		public unsafe float grannysFollowSpeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannysFollowSpeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannysFollowSpeed)) = value;
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x0600046D RID: 1133 RVA: 0x00035944 File Offset: 0x00033B44
		// (set) Token: 0x0600046E RID: 1134 RVA: 0x00004B6A File Offset: 0x00002D6A
		public unsafe float grannysAnimFollowSpeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannysAnimFollowSpeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannysAnimFollowSpeed)) = value;
			}
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x0600046F RID: 1135 RVA: 0x0003596C File Offset: 0x00033B6C
		// (set) Token: 0x06000470 RID: 1136 RVA: 0x00004B85 File Offset: 0x00002D85
		public unsafe bool hidingUnderBed1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_hidingUnderBed1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_hidingUnderBed1)) = value;
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06000471 RID: 1137 RVA: 0x00035994 File Offset: 0x00033B94
		// (set) Token: 0x06000472 RID: 1138 RVA: 0x00004BA0 File Offset: 0x00002DA0
		public unsafe bool hidingUnderBed2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_hidingUnderBed2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_hidingUnderBed2)) = value;
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000473 RID: 1139 RVA: 0x000359BC File Offset: 0x00033BBC
		// (set) Token: 0x06000474 RID: 1140 RVA: 0x00004BBB File Offset: 0x00002DBB
		public unsafe bool hidingUnderBed3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_hidingUnderBed3);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_hidingUnderBed3)) = value;
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x06000475 RID: 1141 RVA: 0x000359E4 File Offset: 0x00033BE4
		// (set) Token: 0x06000476 RID: 1142 RVA: 0x00004BD6 File Offset: 0x00002DD6
		public unsafe bool hidingInCoffin4
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_hidingInCoffin4);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_hidingInCoffin4)) = value;
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000477 RID: 1143 RVA: 0x00035A0C File Offset: 0x00033C0C
		// (set) Token: 0x06000478 RID: 1144 RVA: 0x00004BF1 File Offset: 0x00002DF1
		public unsafe bool hidingInCoffinBY
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_hidingInCoffinBY);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_hidingInCoffinBY)) = value;
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000479 RID: 1145 RVA: 0x00035A34 File Offset: 0x00033C34
		// (set) Token: 0x0600047A RID: 1146 RVA: 0x00004C0C File Offset: 0x00002E0C
		public unsafe bool hidingInCar
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_hidingInCar);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_hidingInCar)) = value;
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x0600047B RID: 1147 RVA: 0x00035A5C File Offset: 0x00033C5C
		// (set) Token: 0x0600047C RID: 1148 RVA: 0x00004C27 File Offset: 0x00002E27
		public unsafe bool playerHiding
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_playerHiding);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_playerHiding)) = value;
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x0600047D RID: 1149 RVA: 0x00035A84 File Offset: 0x00033C84
		// (set) Token: 0x0600047E RID: 1150 RVA: 0x00004C42 File Offset: 0x00002E42
		public unsafe bool playerInHole
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_playerInHole);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_playerInHole)) = value;
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x0600047F RID: 1151 RVA: 0x00035AAC File Offset: 0x00033CAC
		// (set) Token: 0x06000480 RID: 1152 RVA: 0x00004C5D File Offset: 0x00002E5D
		public unsafe bool grannyInBastu
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyInBastu);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyInBastu)) = value;
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000481 RID: 1153 RVA: 0x00035AD4 File Offset: 0x00033CD4
		// (set) Token: 0x06000482 RID: 1154 RVA: 0x00004C78 File Offset: 0x00002E78
		public unsafe bool bastuswitchOn
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_bastuswitchOn);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_bastuswitchOn)) = value;
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06000483 RID: 1155 RVA: 0x00035AFC File Offset: 0x00033CFC
		// (set) Token: 0x06000484 RID: 1156 RVA: 0x00004C93 File Offset: 0x00002E93
		public unsafe bool bastuBomNere
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_bastuBomNere);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_bastuBomNere)) = value;
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000485 RID: 1157 RVA: 0x00035B24 File Offset: 0x00033D24
		// (set) Token: 0x06000486 RID: 1158 RVA: 0x00004CAE File Offset: 0x00002EAE
		public unsafe bool bastuTimeOff
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_bastuTimeOff);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_bastuTimeOff)) = value;
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000487 RID: 1159 RVA: 0x00035B4C File Offset: 0x00033D4C
		// (set) Token: 0x06000488 RID: 1160 RVA: 0x00004CC9 File Offset: 0x00002EC9
		public unsafe float bastuTimer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_bastuTimer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_bastuTimer)) = value;
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000489 RID: 1161 RVA: 0x00035B74 File Offset: 0x00033D74
		// (set) Token: 0x0600048A RID: 1162 RVA: 0x00004CE4 File Offset: 0x00002EE4
		public unsafe float bastuDoorTimer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_bastuDoorTimer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_bastuDoorTimer)) = value;
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x0600048B RID: 1163 RVA: 0x00035B9C File Offset: 0x00033D9C
		// (set) Token: 0x0600048C RID: 1164 RVA: 0x00004CFF File Offset: 0x00002EFF
		public unsafe GameObject bastuDoor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_bastuDoor);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_bastuDoor), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x0600048D RID: 1165 RVA: 0x00035BCC File Offset: 0x00033DCC
		// (set) Token: 0x0600048E RID: 1166 RVA: 0x00004D1E File Offset: 0x00002F1E
		public unsafe NavMeshObstacle bastuDoorCarv
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_bastuDoorCarv);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NavMeshObstacle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_bastuDoorCarv), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x0600048F RID: 1167 RVA: 0x00035BFC File Offset: 0x00033DFC
		// (set) Token: 0x06000490 RID: 1168 RVA: 0x00004D3D File Offset: 0x00002F3D
		public unsafe GameObject bastuBom
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_bastuBom);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_bastuBom), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x06000491 RID: 1169 RVA: 0x00035C2C File Offset: 0x00033E2C
		// (set) Token: 0x06000492 RID: 1170 RVA: 0x00004D5C File Offset: 0x00002F5C
		public unsafe bool StartbastuSafeTimer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_StartbastuSafeTimer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_StartbastuSafeTimer)) = value;
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06000493 RID: 1171 RVA: 0x00035C54 File Offset: 0x00033E54
		// (set) Token: 0x06000494 RID: 1172 RVA: 0x00004D77 File Offset: 0x00002F77
		public unsafe float bastuSafeTimer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_bastuSafeTimer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_bastuSafeTimer)) = value;
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000495 RID: 1173 RVA: 0x00035C7C File Offset: 0x00033E7C
		// (set) Token: 0x06000496 RID: 1174 RVA: 0x00004D92 File Offset: 0x00002F92
		public unsafe Transform player
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_player);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_player), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000497 RID: 1175 RVA: 0x00035CAC File Offset: 0x00033EAC
		// (set) Token: 0x06000498 RID: 1176 RVA: 0x00004DB1 File Offset: 0x00002FB1
		public unsafe GameObject Player
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_Player);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_Player), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000499 RID: 1177 RVA: 0x00035CDC File Offset: 0x00033EDC
		// (set) Token: 0x0600049A RID: 1178 RVA: 0x00004DD0 File Offset: 0x00002FD0
		public unsafe Transform playerPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_playerPos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_playerPos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x0600049B RID: 1179 RVA: 0x00035D0C File Offset: 0x00033F0C
		// (set) Token: 0x0600049C RID: 1180 RVA: 0x00004DEF File Offset: 0x00002FEF
		public unsafe NavMeshAgent navComponent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_navComponent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NavMeshAgent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_navComponent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x0600049D RID: 1181 RVA: 0x00035D3C File Offset: 0x00033F3C
		// (set) Token: 0x0600049E RID: 1182 RVA: 0x00004E0E File Offset: 0x0000300E
		public unsafe float number
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_number);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_number)) = value;
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x0600049F RID: 1183 RVA: 0x00035D64 File Offset: 0x00033F64
		// (set) Token: 0x060004A0 RID: 1184 RVA: 0x00004E29 File Offset: 0x00003029
		public unsafe float speed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_speed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_speed)) = value;
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x060004A1 RID: 1185 RVA: 0x00035D8C File Offset: 0x00033F8C
		// (set) Token: 0x060004A2 RID: 1186 RVA: 0x00004E44 File Offset: 0x00003044
		public unsafe Transform nav1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_nav1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_nav1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x060004A3 RID: 1187 RVA: 0x00035DBC File Offset: 0x00033FBC
		// (set) Token: 0x060004A4 RID: 1188 RVA: 0x00004E63 File Offset: 0x00003063
		public unsafe Transform nav2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_nav2);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_nav2), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x060004A5 RID: 1189 RVA: 0x00035DEC File Offset: 0x00033FEC
		// (set) Token: 0x060004A6 RID: 1190 RVA: 0x00004E82 File Offset: 0x00003082
		public unsafe Transform nav3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_nav3);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_nav3), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x060004A7 RID: 1191 RVA: 0x00035E1C File Offset: 0x0003401C
		// (set) Token: 0x060004A8 RID: 1192 RVA: 0x00004EA1 File Offset: 0x000030A1
		public unsafe Transform nav4
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_nav4);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_nav4), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x060004A9 RID: 1193 RVA: 0x00035E4C File Offset: 0x0003404C
		// (set) Token: 0x060004AA RID: 1194 RVA: 0x00004EC0 File Offset: 0x000030C0
		public unsafe Transform nav5
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_nav5);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_nav5), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x060004AB RID: 1195 RVA: 0x00035E7C File Offset: 0x0003407C
		// (set) Token: 0x060004AC RID: 1196 RVA: 0x00004EDF File Offset: 0x000030DF
		public unsafe Transform nav6
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_nav6);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_nav6), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x060004AD RID: 1197 RVA: 0x00035EAC File Offset: 0x000340AC
		// (set) Token: 0x060004AE RID: 1198 RVA: 0x00004EFE File Offset: 0x000030FE
		public unsafe Transform nav7
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_nav7);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_nav7), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x060004AF RID: 1199 RVA: 0x00035EDC File Offset: 0x000340DC
		// (set) Token: 0x060004B0 RID: 1200 RVA: 0x00004F1D File Offset: 0x0000311D
		public unsafe Transform nav8
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_nav8);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_nav8), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x060004B1 RID: 1201 RVA: 0x00035F0C File Offset: 0x0003410C
		// (set) Token: 0x060004B2 RID: 1202 RVA: 0x00004F3C File Offset: 0x0000313C
		public unsafe Transform nav9
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_nav9);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_nav9), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x060004B3 RID: 1203 RVA: 0x00035F3C File Offset: 0x0003413C
		// (set) Token: 0x060004B4 RID: 1204 RVA: 0x00004F5B File Offset: 0x0000315B
		public unsafe Transform nav10
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_nav10);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_nav10), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x060004B5 RID: 1205 RVA: 0x00035F6C File Offset: 0x0003416C
		// (set) Token: 0x060004B6 RID: 1206 RVA: 0x00004F7A File Offset: 0x0000317A
		public unsafe Transform nav11
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_nav11);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_nav11), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x060004B7 RID: 1207 RVA: 0x00035F9C File Offset: 0x0003419C
		// (set) Token: 0x060004B8 RID: 1208 RVA: 0x00004F99 File Offset: 0x00003199
		public unsafe Transform nav12
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_nav12);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_nav12), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x060004B9 RID: 1209 RVA: 0x00035FCC File Offset: 0x000341CC
		// (set) Token: 0x060004BA RID: 1210 RVA: 0x00004FB8 File Offset: 0x000031B8
		public unsafe Transform nav13
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_nav13);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_nav13), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x060004BB RID: 1211 RVA: 0x00035FFC File Offset: 0x000341FC
		// (set) Token: 0x060004BC RID: 1212 RVA: 0x00004FD7 File Offset: 0x000031D7
		public unsafe Transform nav14
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_nav14);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_nav14), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x060004BD RID: 1213 RVA: 0x0003602C File Offset: 0x0003422C
		// (set) Token: 0x060004BE RID: 1214 RVA: 0x00004FF6 File Offset: 0x000031F6
		public unsafe Transform nav15
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_nav15);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_nav15), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x060004BF RID: 1215 RVA: 0x0003605C File Offset: 0x0003425C
		// (set) Token: 0x060004C0 RID: 1216 RVA: 0x00005015 File Offset: 0x00003215
		public unsafe Transform nav16
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_nav16);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_nav16), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x060004C1 RID: 1217 RVA: 0x0003608C File Offset: 0x0003428C
		// (set) Token: 0x060004C2 RID: 1218 RVA: 0x00005034 File Offset: 0x00003234
		public unsafe bool seePlayer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_seePlayer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_seePlayer)) = value;
			}
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x060004C3 RID: 1219 RVA: 0x000360B4 File Offset: 0x000342B4
		// (set) Token: 0x060004C4 RID: 1220 RVA: 0x0000504F File Offset: 0x0000324F
		public unsafe bool seePlayerTimer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_seePlayerTimer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_seePlayerTimer)) = value;
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x060004C5 RID: 1221 RVA: 0x000360DC File Offset: 0x000342DC
		// (set) Token: 0x060004C6 RID: 1222 RVA: 0x0000506A File Offset: 0x0000326A
		public unsafe float offScreenDot
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_offScreenDot);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_offScreenDot)) = value;
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x060004C7 RID: 1223 RVA: 0x00036104 File Offset: 0x00034304
		// (set) Token: 0x060004C8 RID: 1224 RVA: 0x00005085 File Offset: 0x00003285
		public unsafe bool waypointStop
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_waypointStop);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_waypointStop)) = value;
			}
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x060004C9 RID: 1225 RVA: 0x0003612C File Offset: 0x0003432C
		// (set) Token: 0x060004CA RID: 1226 RVA: 0x000050A0 File Offset: 0x000032A0
		public unsafe bool waypointStart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_waypointStart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_waypointStart)) = value;
			}
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x060004CB RID: 1227 RVA: 0x00036154 File Offset: 0x00034354
		// (set) Token: 0x060004CC RID: 1228 RVA: 0x000050BB File Offset: 0x000032BB
		public unsafe float distanceWaypoint
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_distanceWaypoint);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_distanceWaypoint)) = value;
			}
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x060004CD RID: 1229 RVA: 0x0003617C File Offset: 0x0003437C
		// (set) Token: 0x060004CE RID: 1230 RVA: 0x000050D6 File Offset: 0x000032D6
		public unsafe float distance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_distance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_distance)) = value;
			}
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x060004CF RID: 1231 RVA: 0x000361A4 File Offset: 0x000343A4
		// (set) Token: 0x060004D0 RID: 1232 RVA: 0x000050F1 File Offset: 0x000032F1
		public unsafe float attackDistance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_attackDistance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_attackDistance)) = value;
			}
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x060004D1 RID: 1233 RVA: 0x000361CC File Offset: 0x000343CC
		// (set) Token: 0x060004D2 RID: 1234 RVA: 0x0000510C File Offset: 0x0000330C
		public unsafe bool waypointWaitTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_waypointWaitTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_waypointWaitTime)) = value;
			}
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x060004D3 RID: 1235 RVA: 0x000361F4 File Offset: 0x000343F4
		// (set) Token: 0x060004D4 RID: 1236 RVA: 0x00005127 File Offset: 0x00003327
		public unsafe bool timerOnOff
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_timerOnOff);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_timerOnOff)) = value;
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x060004D5 RID: 1237 RVA: 0x0003621C File Offset: 0x0003441C
		// (set) Token: 0x060004D6 RID: 1238 RVA: 0x00005142 File Offset: 0x00003342
		public unsafe float timer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_timer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_timer)) = value;
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x060004D7 RID: 1239 RVA: 0x00036244 File Offset: 0x00034444
		// (set) Token: 0x060004D8 RID: 1240 RVA: 0x0000515D File Offset: 0x0000335D
		public unsafe float timerSee
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_timerSee);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_timerSee)) = value;
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x060004D9 RID: 1241 RVA: 0x0003626C File Offset: 0x0003446C
		// (set) Token: 0x060004DA RID: 1242 RVA: 0x00005178 File Offset: 0x00003378
		public unsafe float timerSearch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_timerSearch);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_timerSearch)) = value;
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x060004DB RID: 1243 RVA: 0x00036294 File Offset: 0x00034494
		// (set) Token: 0x060004DC RID: 1244 RVA: 0x00005193 File Offset: 0x00003393
		public unsafe float timerBed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_timerBed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_timerBed)) = value;
			}
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x060004DD RID: 1245 RVA: 0x000362BC File Offset: 0x000344BC
		// (set) Token: 0x060004DE RID: 1246 RVA: 0x000051AE File Offset: 0x000033AE
		public unsafe float safeTimer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_safeTimer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_safeTimer)) = value;
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x060004DF RID: 1247 RVA: 0x000362E4 File Offset: 0x000344E4
		// (set) Token: 0x060004E0 RID: 1248 RVA: 0x000051C9 File Offset: 0x000033C9
		public unsafe float safeTimerStandStill
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_safeTimerStandStill);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_safeTimerStandStill)) = value;
			}
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x060004E1 RID: 1249 RVA: 0x0003630C File Offset: 0x0003450C
		// (set) Token: 0x060004E2 RID: 1250 RVA: 0x000051E4 File Offset: 0x000033E4
		public unsafe bool resetSafeTimer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_resetSafeTimer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_resetSafeTimer)) = value;
			}
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x060004E3 RID: 1251 RVA: 0x00036334 File Offset: 0x00034534
		// (set) Token: 0x060004E4 RID: 1252 RVA: 0x000051FF File Offset: 0x000033FF
		public unsafe bool startTimerSearch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_startTimerSearch);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_startTimerSearch)) = value;
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x060004E5 RID: 1253 RVA: 0x0003635C File Offset: 0x0003455C
		// (set) Token: 0x060004E6 RID: 1254 RVA: 0x0000521A File Offset: 0x0000341A
		public unsafe bool GrannySearching
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_GrannySearching);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_GrannySearching)) = value;
			}
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x060004E7 RID: 1255 RVA: 0x00036384 File Offset: 0x00034584
		// (set) Token: 0x060004E8 RID: 1256 RVA: 0x00005235 File Offset: 0x00003435
		public unsafe bool GrannySearch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_GrannySearch);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_GrannySearch)) = value;
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x060004E9 RID: 1257 RVA: 0x000363AC File Offset: 0x000345AC
		// (set) Token: 0x060004EA RID: 1258 RVA: 0x00005250 File Offset: 0x00003450
		public unsafe bool GrannyMoving
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_GrannyMoving);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_GrannyMoving)) = value;
			}
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x060004EB RID: 1259 RVA: 0x000363D4 File Offset: 0x000345D4
		// (set) Token: 0x060004EC RID: 1260 RVA: 0x0000526B File Offset: 0x0000346B
		public unsafe bool attackingPlayer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_attackingPlayer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_attackingPlayer)) = value;
			}
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x060004ED RID: 1261 RVA: 0x000363FC File Offset: 0x000345FC
		// (set) Token: 0x060004EE RID: 1262 RVA: 0x00005286 File Offset: 0x00003486
		public unsafe bool huntPlayer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_huntPlayer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_huntPlayer)) = value;
			}
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x060004EF RID: 1263 RVA: 0x00036424 File Offset: 0x00034624
		// (set) Token: 0x060004F0 RID: 1264 RVA: 0x000052A1 File Offset: 0x000034A1
		public unsafe bool grannyIsFollow
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyIsFollow);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyIsFollow)) = value;
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x060004F1 RID: 1265 RVA: 0x0003644C File Offset: 0x0003464C
		// (set) Token: 0x060004F2 RID: 1266 RVA: 0x000052BC File Offset: 0x000034BC
		public unsafe GameObject animationHolder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_animationHolder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_animationHolder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x060004F3 RID: 1267 RVA: 0x0003647C File Offset: 0x0003467C
		// (set) Token: 0x060004F4 RID: 1268 RVA: 0x000052DB File Offset: 0x000034DB
		public unsafe bool startWalk
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_startWalk);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_startWalk)) = value;
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x060004F5 RID: 1269 RVA: 0x000364A4 File Offset: 0x000346A4
		// (set) Token: 0x060004F6 RID: 1270 RVA: 0x000052F6 File Offset: 0x000034F6
		public unsafe bool stopWalk
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_stopWalk);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_stopWalk)) = value;
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x060004F7 RID: 1271 RVA: 0x000364CC File Offset: 0x000346CC
		// (set) Token: 0x060004F8 RID: 1272 RVA: 0x00005311 File Offset: 0x00003511
		public unsafe bool startAttack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_startAttack);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_startAttack)) = value;
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x060004F9 RID: 1273 RVA: 0x000364F4 File Offset: 0x000346F4
		// (set) Token: 0x060004FA RID: 1274 RVA: 0x0000532C File Offset: 0x0000352C
		public unsafe bool grannyHearPlayer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyHearPlayer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyHearPlayer)) = value;
			}
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x060004FB RID: 1275 RVA: 0x0003651C File Offset: 0x0003471C
		// (set) Token: 0x060004FC RID: 1276 RVA: 0x00005347 File Offset: 0x00003547
		public unsafe bool grannyHearObject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyHearObject);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyHearObject)) = value;
			}
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x060004FD RID: 1277 RVA: 0x00036544 File Offset: 0x00034744
		// (set) Token: 0x060004FE RID: 1278 RVA: 0x00005362 File Offset: 0x00003562
		public unsafe bool playerHidingUnderBed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_playerHidingUnderBed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_playerHidingUnderBed)) = value;
			}
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x060004FF RID: 1279 RVA: 0x0003656C File Offset: 0x0003476C
		// (set) Token: 0x06000500 RID: 1280 RVA: 0x0000537D File Offset: 0x0000357D
		public unsafe bool playerHidingInCoffin
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_playerHidingInCoffin);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_playerHidingInCoffin)) = value;
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x06000501 RID: 1281 RVA: 0x00036594 File Offset: 0x00034794
		// (set) Token: 0x06000502 RID: 1282 RVA: 0x00005398 File Offset: 0x00003598
		public unsafe bool playerHidingInCoffinBackyard
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_playerHidingInCoffinBackyard);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_playerHidingInCoffinBackyard)) = value;
			}
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x06000503 RID: 1283 RVA: 0x000365BC File Offset: 0x000347BC
		// (set) Token: 0x06000504 RID: 1284 RVA: 0x000053B3 File Offset: 0x000035B3
		public unsafe bool playerHidingInCar
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_playerHidingInCar);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_playerHidingInCar)) = value;
			}
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x06000505 RID: 1285 RVA: 0x000365E4 File Offset: 0x000347E4
		// (set) Token: 0x06000506 RID: 1286 RVA: 0x000053CE File Offset: 0x000035CE
		public unsafe bool grannyStandBesideCar
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyStandBesideCar);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyStandBesideCar)) = value;
			}
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06000507 RID: 1287 RVA: 0x0003660C File Offset: 0x0003480C
		// (set) Token: 0x06000508 RID: 1288 RVA: 0x000053E9 File Offset: 0x000035E9
		public unsafe bool grannyLookUnderBed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyLookUnderBed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyLookUnderBed)) = value;
			}
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06000509 RID: 1289 RVA: 0x00036634 File Offset: 0x00034834
		// (set) Token: 0x0600050A RID: 1290 RVA: 0x00005404 File Offset: 0x00003604
		public unsafe GameObject allBedButtons
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_allBedButtons);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_allBedButtons), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x0600050B RID: 1291 RVA: 0x00036664 File Offset: 0x00034864
		// (set) Token: 0x0600050C RID: 1292 RVA: 0x00005423 File Offset: 0x00003623
		public unsafe bool playerGetCaught
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_playerGetCaught);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_playerGetCaught)) = value;
			}
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x0600050D RID: 1293 RVA: 0x0003668C File Offset: 0x0003488C
		// (set) Token: 0x0600050E RID: 1294 RVA: 0x0000543E File Offset: 0x0000363E
		public unsafe bool PlayerEscaped
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_PlayerEscaped);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_PlayerEscaped)) = value;
			}
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x0600050F RID: 1295 RVA: 0x000366B4 File Offset: 0x000348B4
		// (set) Token: 0x06000510 RID: 1296 RVA: 0x00005459 File Offset: 0x00003659
		public unsafe bool PlayerDead
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_PlayerDead);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_PlayerDead)) = value;
			}
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06000511 RID: 1297 RVA: 0x000366DC File Offset: 0x000348DC
		// (set) Token: 0x06000512 RID: 1298 RVA: 0x00005474 File Offset: 0x00003674
		public unsafe bool checkInstansName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_checkInstansName);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_checkInstansName)) = value;
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06000513 RID: 1299 RVA: 0x00036704 File Offset: 0x00034904
		// (set) Token: 0x06000514 RID: 1300 RVA: 0x0000548F File Offset: 0x0000368F
		public unsafe bool playerFallDeath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_playerFallDeath);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_playerFallDeath)) = value;
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x06000515 RID: 1301 RVA: 0x0003672C File Offset: 0x0003492C
		// (set) Token: 0x06000516 RID: 1302 RVA: 0x000054AA File Offset: 0x000036AA
		public unsafe bool dontHitPlayer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_dontHitPlayer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_dontHitPlayer)) = value;
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x06000517 RID: 1303 RVA: 0x00036754 File Offset: 0x00034954
		// (set) Token: 0x06000518 RID: 1304 RVA: 0x000054C5 File Offset: 0x000036C5
		public unsafe GameObject doorRay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_doorRay);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_doorRay), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x06000519 RID: 1305 RVA: 0x00036784 File Offset: 0x00034984
		// (set) Token: 0x0600051A RID: 1306 RVA: 0x000054E4 File Offset: 0x000036E4
		public unsafe GameObject checkGround
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_checkGround);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_checkGround), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x0600051B RID: 1307 RVA: 0x000367B4 File Offset: 0x000349B4
		// (set) Token: 0x0600051C RID: 1308 RVA: 0x00005503 File Offset: 0x00003703
		public unsafe float seeClosedDoorTimer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_seeClosedDoorTimer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_seeClosedDoorTimer)) = value;
			}
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x0600051D RID: 1309 RVA: 0x000367DC File Offset: 0x000349DC
		// (set) Token: 0x0600051E RID: 1310 RVA: 0x0000551E File Offset: 0x0000371E
		public unsafe bool grannySeeDoor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannySeeDoor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannySeeDoor)) = value;
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x0600051F RID: 1311 RVA: 0x00036804 File Offset: 0x00034A04
		// (set) Token: 0x06000520 RID: 1312 RVA: 0x00005539 File Offset: 0x00003739
		public unsafe bool grannySeeLockedDoor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannySeeLockedDoor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannySeeLockedDoor)) = value;
			}
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000521 RID: 1313 RVA: 0x0003682C File Offset: 0x00034A2C
		// (set) Token: 0x06000522 RID: 1314 RVA: 0x00005554 File Offset: 0x00003754
		public unsafe bool stopSeeLockedDoor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_stopSeeLockedDoor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_stopSeeLockedDoor)) = value;
			}
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06000523 RID: 1315 RVA: 0x00036854 File Offset: 0x00034A54
		// (set) Token: 0x06000524 RID: 1316 RVA: 0x0000556F File Offset: 0x0000376F
		public unsafe bool grannyNOTSeeDoor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyNOTSeeDoor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyNOTSeeDoor)) = value;
			}
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000525 RID: 1317 RVA: 0x0003687C File Offset: 0x00034A7C
		// (set) Token: 0x06000526 RID: 1318 RVA: 0x0000558A File Offset: 0x0000378A
		public unsafe GameObject gameController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_gameController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_gameController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06000527 RID: 1319 RVA: 0x000368AC File Offset: 0x00034AAC
		// (set) Token: 0x06000528 RID: 1320 RVA: 0x000055A9 File Offset: 0x000037A9
		public unsafe bool playerCaughtLastTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_playerCaughtLastTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_playerCaughtLastTime)) = value;
			}
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x06000529 RID: 1321 RVA: 0x000368D4 File Offset: 0x00034AD4
		// (set) Token: 0x0600052A RID: 1322 RVA: 0x000055C4 File Offset: 0x000037C4
		public unsafe GameObject playerHukaKnapp
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_playerHukaKnapp);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_playerHukaKnapp), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x0600052B RID: 1323 RVA: 0x00036904 File Offset: 0x00034B04
		// (set) Token: 0x0600052C RID: 1324 RVA: 0x000055E3 File Offset: 0x000037E3
		public unsafe GameObject playerHukaKnappParent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_playerHukaKnappParent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_playerHukaKnappParent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x0600052D RID: 1325 RVA: 0x00036934 File Offset: 0x00034B34
		// (set) Token: 0x0600052E RID: 1326 RVA: 0x00005602 File Offset: 0x00003802
		public unsafe GameObject optionButton
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_optionButton);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_optionButton), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x0600052F RID: 1327 RVA: 0x00036964 File Offset: 0x00034B64
		// (set) Token: 0x06000530 RID: 1328 RVA: 0x00005621 File Offset: 0x00003821
		public unsafe Transform PlayerCoffinPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_PlayerCoffinPos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_PlayerCoffinPos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x06000531 RID: 1329 RVA: 0x00036994 File Offset: 0x00034B94
		// (set) Token: 0x06000532 RID: 1330 RVA: 0x00005640 File Offset: 0x00003840
		public unsafe Transform PlayerCoffinBYPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_PlayerCoffinBYPos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_PlayerCoffinBYPos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000533 RID: 1331 RVA: 0x000369C4 File Offset: 0x00034BC4
		// (set) Token: 0x06000534 RID: 1332 RVA: 0x0000565F File Offset: 0x0000385F
		public unsafe Transform PlayerCarPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_PlayerCarPos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_PlayerCarPos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06000535 RID: 1333 RVA: 0x000369F4 File Offset: 0x00034BF4
		// (set) Token: 0x06000536 RID: 1334 RVA: 0x0000567E File Offset: 0x0000387E
		public unsafe GameObject coffinLock
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_coffinLock);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_coffinLock), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06000537 RID: 1335 RVA: 0x00036A24 File Offset: 0x00034C24
		// (set) Token: 0x06000538 RID: 1336 RVA: 0x0000569D File Offset: 0x0000389D
		public unsafe GameObject coffinLockBY
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_coffinLockBY);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_coffinLockBY), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x06000539 RID: 1337 RVA: 0x00036A54 File Offset: 0x00034C54
		// (set) Token: 0x0600053A RID: 1338 RVA: 0x000056BC File Offset: 0x000038BC
		public unsafe GameObject Spider
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_Spider);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_Spider), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x0600053B RID: 1339 RVA: 0x00036A84 File Offset: 0x00034C84
		// (set) Token: 0x0600053C RID: 1340 RVA: 0x000056DB File Offset: 0x000038DB
		public unsafe GameObject bearTrap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_bearTrap);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_bearTrap), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x0600053D RID: 1341 RVA: 0x00036AB4 File Offset: 0x00034CB4
		// (set) Token: 0x0600053E RID: 1342 RVA: 0x000056FA File Offset: 0x000038FA
		public unsafe GameObject bearTrapOrganic
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_bearTrapOrganic);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_bearTrapOrganic), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x0600053F RID: 1343 RVA: 0x00036AE4 File Offset: 0x00034CE4
		// (set) Token: 0x06000540 RID: 1344 RVA: 0x00005719 File Offset: 0x00003919
		public unsafe Transform bearTrapSP
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_bearTrapSP);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_bearTrapSP), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x06000541 RID: 1345 RVA: 0x00036B14 File Offset: 0x00034D14
		// (set) Token: 0x06000542 RID: 1346 RVA: 0x00005738 File Offset: 0x00003938
		public unsafe bool droppingBeartrap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_droppingBeartrap);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_droppingBeartrap)) = value;
			}
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x06000543 RID: 1347 RVA: 0x00036B3C File Offset: 0x00034D3C
		// (set) Token: 0x06000544 RID: 1348 RVA: 0x00005753 File Offset: 0x00003953
		public unsafe bool soundPlaying
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_soundPlaying);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_soundPlaying)) = value;
			}
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x06000545 RID: 1349 RVA: 0x00036B64 File Offset: 0x00034D64
		// (set) Token: 0x06000546 RID: 1350 RVA: 0x0000576E File Offset: 0x0000396E
		public unsafe GameObject soundHolder1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_soundHolder1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_soundHolder1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06000547 RID: 1351 RVA: 0x00036B94 File Offset: 0x00034D94
		// (set) Token: 0x06000548 RID: 1352 RVA: 0x0000578D File Offset: 0x0000398D
		public unsafe GameObject soundHolder2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_soundHolder2);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_soundHolder2), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000549 RID: 1353 RVA: 0x00036BC4 File Offset: 0x00034DC4
		// (set) Token: 0x0600054A RID: 1354 RVA: 0x000057AC File Offset: 0x000039AC
		public unsafe GameObject soundHolder3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_soundHolder3);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_soundHolder3), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x0600054B RID: 1355 RVA: 0x00036BF4 File Offset: 0x00034DF4
		// (set) Token: 0x0600054C RID: 1356 RVA: 0x000057CB File Offset: 0x000039CB
		public unsafe GameObject playerSounds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_playerSounds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_playerSounds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x0600054D RID: 1357 RVA: 0x00036C24 File Offset: 0x00034E24
		// (set) Token: 0x0600054E RID: 1358 RVA: 0x000057EA File Offset: 0x000039EA
		public unsafe GameObject grannySounds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannySounds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannySounds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x0600054F RID: 1359 RVA: 0x00036C54 File Offset: 0x00034E54
		// (set) Token: 0x06000550 RID: 1360 RVA: 0x00005809 File Offset: 0x00003A09
		public unsafe Il2CppReferenceArray<GameObject> NPoints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_NPoints);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<GameObject>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_NPoints), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x06000551 RID: 1361 RVA: 0x00036C84 File Offset: 0x00034E84
		// (set) Token: 0x06000552 RID: 1362 RVA: 0x00005828 File Offset: 0x00003A28
		public unsafe bool seeStairs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_seeStairs);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_seeStairs)) = value;
			}
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06000553 RID: 1363 RVA: 0x00036CAC File Offset: 0x00034EAC
		// (set) Token: 0x06000554 RID: 1364 RVA: 0x00005843 File Offset: 0x00003A43
		public unsafe bool hitByArrow
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_hitByArrow);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_hitByArrow)) = value;
			}
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000555 RID: 1365 RVA: 0x00036CD4 File Offset: 0x00034ED4
		// (set) Token: 0x06000556 RID: 1366 RVA: 0x0000585E File Offset: 0x00003A5E
		public unsafe bool hitByGun
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_hitByGun);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_hitByGun)) = value;
			}
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06000557 RID: 1367 RVA: 0x00036CFC File Offset: 0x00034EFC
		// (set) Token: 0x06000558 RID: 1368 RVA: 0x00005879 File Offset: 0x00003A79
		public unsafe bool hitByCar
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_hitByCar);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_hitByCar)) = value;
			}
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06000559 RID: 1369 RVA: 0x00036D24 File Offset: 0x00034F24
		// (set) Token: 0x0600055A RID: 1370 RVA: 0x00005894 File Offset: 0x00003A94
		public unsafe bool hitByPepper
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_hitByPepper);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_hitByPepper)) = value;
			}
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x0600055B RID: 1371 RVA: 0x00036D4C File Offset: 0x00034F4C
		// (set) Token: 0x0600055C RID: 1372 RVA: 0x000058AF File Offset: 0x00003AAF
		public unsafe bool hitByPepperStart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_hitByPepperStart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_hitByPepperStart)) = value;
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x0600055D RID: 1373 RVA: 0x00036D74 File Offset: 0x00034F74
		// (set) Token: 0x0600055E RID: 1374 RVA: 0x000058CA File Offset: 0x00003ACA
		public unsafe bool freeze
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_freeze);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_freeze)) = value;
			}
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x0600055F RID: 1375 RVA: 0x00036D9C File Offset: 0x00034F9C
		// (set) Token: 0x06000560 RID: 1376 RVA: 0x000058E5 File Offset: 0x00003AE5
		public unsafe bool bastuKilled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_bastuKilled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_bastuKilled)) = value;
			}
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000561 RID: 1377 RVA: 0x00036DC4 File Offset: 0x00034FC4
		// (set) Token: 0x06000562 RID: 1378 RVA: 0x00005900 File Offset: 0x00003B00
		public unsafe bool ragdollSpawn
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_ragdollSpawn);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_ragdollSpawn)) = value;
			}
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x06000563 RID: 1379 RVA: 0x00036DEC File Offset: 0x00034FEC
		// (set) Token: 0x06000564 RID: 1380 RVA: 0x0000591B File Offset: 0x00003B1B
		public unsafe Transform grannyRagdoll
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyRagdoll);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyRagdoll), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x06000565 RID: 1381 RVA: 0x00036E1C File Offset: 0x0003501C
		// (set) Token: 0x06000566 RID: 1382 RVA: 0x0000593A File Offset: 0x00003B3A
		public unsafe Transform grannyForceRagdoll
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyForceRagdoll);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyForceRagdoll), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x06000567 RID: 1383 RVA: 0x00036E4C File Offset: 0x0003504C
		// (set) Token: 0x06000568 RID: 1384 RVA: 0x00005959 File Offset: 0x00003B59
		public unsafe Transform grannyFreezedoll
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyFreezedoll);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyFreezedoll), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x06000569 RID: 1385 RVA: 0x00036E7C File Offset: 0x0003507C
		// (set) Token: 0x0600056A RID: 1386 RVA: 0x00005978 File Offset: 0x00003B78
		public unsafe GameObject grannyDisaper
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyDisaper);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyDisaper), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x0600056B RID: 1387 RVA: 0x00036EAC File Offset: 0x000350AC
		// (set) Token: 0x0600056C RID: 1388 RVA: 0x00005997 File Offset: 0x00003B97
		public unsafe GameObject grannyGoneNormalText1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyGoneNormalText1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyGoneNormalText1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x0600056D RID: 1389 RVA: 0x00036EDC File Offset: 0x000350DC
		// (set) Token: 0x0600056E RID: 1390 RVA: 0x000059B6 File Offset: 0x00003BB6
		public unsafe GameObject grannyGoneEasyText1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyGoneEasyText1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyGoneEasyText1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x0600056F RID: 1391 RVA: 0x00036F0C File Offset: 0x0003510C
		// (set) Token: 0x06000570 RID: 1392 RVA: 0x000059D5 File Offset: 0x00003BD5
		public unsafe GameObject grannyGoneHardText1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyGoneHardText1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyGoneHardText1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x06000571 RID: 1393 RVA: 0x00036F3C File Offset: 0x0003513C
		// (set) Token: 0x06000572 RID: 1394 RVA: 0x000059F4 File Offset: 0x00003BF4
		public unsafe GameObject grannyGoneExtremeText1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyGoneExtremeText1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyGoneExtremeText1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x06000573 RID: 1395 RVA: 0x00036F6C File Offset: 0x0003516C
		// (set) Token: 0x06000574 RID: 1396 RVA: 0x00005A13 File Offset: 0x00003C13
		public unsafe GameObject grannyGoneEasyShotText
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyGoneEasyShotText);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyGoneEasyShotText), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x06000575 RID: 1397 RVA: 0x00036F9C File Offset: 0x0003519C
		// (set) Token: 0x06000576 RID: 1398 RVA: 0x00005A32 File Offset: 0x00003C32
		public unsafe GameObject grannyGoneNormalShotText
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyGoneNormalShotText);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyGoneNormalShotText), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x06000577 RID: 1399 RVA: 0x00036FCC File Offset: 0x000351CC
		// (set) Token: 0x06000578 RID: 1400 RVA: 0x00005A51 File Offset: 0x00003C51
		public unsafe GameObject grannyGoneHardShotText
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyGoneHardShotText);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyGoneHardShotText), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x06000579 RID: 1401 RVA: 0x00036FFC File Offset: 0x000351FC
		// (set) Token: 0x0600057A RID: 1402 RVA: 0x00005A70 File Offset: 0x00003C70
		public unsafe GameObject grannyGoneExtremeShotText
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyGoneExtremeShotText);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyGoneExtremeShotText), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x0600057B RID: 1403 RVA: 0x0003702C File Offset: 0x0003522C
		// (set) Token: 0x0600057C RID: 1404 RVA: 0x00005A8F File Offset: 0x00003C8F
		public unsafe float grannysVarSpeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannysVarSpeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannysVarSpeed)) = value;
			}
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x0600057D RID: 1405 RVA: 0x00037054 File Offset: 0x00035254
		// (set) Token: 0x0600057E RID: 1406 RVA: 0x00005AAA File Offset: 0x00003CAA
		public unsafe float grannysAnimSpeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannysAnimSpeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannysAnimSpeed)) = value;
			}
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x0600057F RID: 1407 RVA: 0x0003707C File Offset: 0x0003527C
		// (set) Token: 0x06000580 RID: 1408 RVA: 0x00005AC5 File Offset: 0x00003CC5
		public unsafe bool turnFacePlayer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_turnFacePlayer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_turnFacePlayer)) = value;
			}
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x06000581 RID: 1409 RVA: 0x000370A4 File Offset: 0x000352A4
		// (set) Token: 0x06000582 RID: 1410 RVA: 0x00005AE0 File Offset: 0x00003CE0
		public unsafe bool playerInPrison
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_playerInPrison);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_playerInPrison)) = value;
			}
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x06000583 RID: 1411 RVA: 0x000370CC File Offset: 0x000352CC
		// (set) Token: 0x06000584 RID: 1412 RVA: 0x00005AFB File Offset: 0x00003CFB
		public unsafe bool prisondoorClosed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_prisondoorClosed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_prisondoorClosed)) = value;
			}
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x06000585 RID: 1413 RVA: 0x000370F4 File Offset: 0x000352F4
		// (set) Token: 0x06000586 RID: 1414 RVA: 0x00005B16 File Offset: 0x00003D16
		public unsafe bool playerNearGranny
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_playerNearGranny);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_playerNearGranny)) = value;
			}
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x06000587 RID: 1415 RVA: 0x0003711C File Offset: 0x0003531C
		// (set) Token: 0x06000588 RID: 1416 RVA: 0x00005B31 File Offset: 0x00003D31
		public unsafe bool GrannyGonnaSmack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_GrannyGonnaSmack);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_GrannyGonnaSmack)) = value;
			}
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x06000589 RID: 1417 RVA: 0x00037144 File Offset: 0x00035344
		// (set) Token: 0x0600058A RID: 1418 RVA: 0x00005B4C File Offset: 0x00003D4C
		public unsafe bool playerHaveTeddy
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_playerHaveTeddy);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_playerHaveTeddy)) = value;
			}
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x0600058B RID: 1419 RVA: 0x0003716C File Offset: 0x0003536C
		// (set) Token: 0x0600058C RID: 1420 RVA: 0x00005B67 File Offset: 0x00003D67
		public unsafe bool spiderIsDead
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_spiderIsDead);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_spiderIsDead)) = value;
			}
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x0600058D RID: 1421 RVA: 0x00037194 File Offset: 0x00035394
		// (set) Token: 0x0600058E RID: 1422 RVA: 0x00005B82 File Offset: 0x00003D82
		public unsafe bool playerStartCar
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_playerStartCar);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_playerStartCar)) = value;
			}
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x0600058F RID: 1423 RVA: 0x000371BC File Offset: 0x000353BC
		// (set) Token: 0x06000590 RID: 1424 RVA: 0x00005B9D File Offset: 0x00003D9D
		public unsafe bool grannyEyeColorTimerOn
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyEyeColorTimerOn);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyEyeColorTimerOn)) = value;
			}
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x06000591 RID: 1425 RVA: 0x000371E4 File Offset: 0x000353E4
		// (set) Token: 0x06000592 RID: 1426 RVA: 0x00005BB8 File Offset: 0x00003DB8
		public unsafe float grannyEyeColorTimer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyEyeColorTimer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyEyeColorTimer)) = value;
			}
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x06000593 RID: 1427 RVA: 0x0003720C File Offset: 0x0003540C
		// (set) Token: 0x06000594 RID: 1428 RVA: 0x00005BD3 File Offset: 0x00003DD3
		public unsafe float blindTimer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_blindTimer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_blindTimer)) = value;
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x06000595 RID: 1429 RVA: 0x00037234 File Offset: 0x00035434
		// (set) Token: 0x06000596 RID: 1430 RVA: 0x00005BEE File Offset: 0x00003DEE
		public unsafe bool grannyPepperReact
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyPepperReact);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyPepperReact)) = value;
			}
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x06000597 RID: 1431 RVA: 0x0003725C File Offset: 0x0003545C
		// (set) Token: 0x06000598 RID: 1432 RVA: 0x00005C09 File Offset: 0x00003E09
		public unsafe GameObject grannyEyeColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyEyeColor);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyEyeColor), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x06000599 RID: 1433 RVA: 0x0003728C File Offset: 0x0003548C
		// (set) Token: 0x0600059A RID: 1434 RVA: 0x00005C28 File Offset: 0x00003E28
		public unsafe GameObject teddyMusicHolder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_teddyMusicHolder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_teddyMusicHolder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x0600059B RID: 1435 RVA: 0x000372BC File Offset: 0x000354BC
		// (set) Token: 0x0600059C RID: 1436 RVA: 0x00005C47 File Offset: 0x00003E47
		public unsafe GameObject GrannyHuntMusicHolderNightmare
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_GrannyHuntMusicHolderNightmare);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_GrannyHuntMusicHolderNightmare), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x0600059D RID: 1437 RVA: 0x000372EC File Offset: 0x000354EC
		// (set) Token: 0x0600059E RID: 1438 RVA: 0x00005C66 File Offset: 0x00003E66
		public unsafe GameObject GrannyHuntMusicHolder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_GrannyHuntMusicHolder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_GrannyHuntMusicHolder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x0600059F RID: 1439 RVA: 0x0003731C File Offset: 0x0003551C
		// (set) Token: 0x060005A0 RID: 1440 RVA: 0x00005C85 File Offset: 0x00003E85
		public unsafe GameObject startCarButton
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_startCarButton);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_startCarButton), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x060005A1 RID: 1441 RVA: 0x0003734C File Offset: 0x0003554C
		// (set) Token: 0x060005A2 RID: 1442 RVA: 0x00005CA4 File Offset: 0x00003EA4
		public unsafe GameObject forwardButton
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_forwardButton);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_forwardButton), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x060005A3 RID: 1443 RVA: 0x0003737C File Offset: 0x0003557C
		// (set) Token: 0x060005A4 RID: 1444 RVA: 0x00005CC3 File Offset: 0x00003EC3
		public unsafe GameObject reverseButton
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_reverseButton);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_reverseButton), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x060005A5 RID: 1445 RVA: 0x000373AC File Offset: 0x000355AC
		// (set) Token: 0x060005A6 RID: 1446 RVA: 0x00005CE2 File Offset: 0x00003EE2
		public unsafe GameObject engineOnSound
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_engineOnSound);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_engineOnSound), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x060005A7 RID: 1447 RVA: 0x000373DC File Offset: 0x000355DC
		// (set) Token: 0x060005A8 RID: 1448 RVA: 0x00005D01 File Offset: 0x00003F01
		public unsafe GameObject engineOffSound
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_engineOffSound);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_engineOffSound), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x060005A9 RID: 1449 RVA: 0x0003740C File Offset: 0x0003560C
		// (set) Token: 0x060005AA RID: 1450 RVA: 0x00005D20 File Offset: 0x00003F20
		public unsafe GameObject engineStartSound
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_engineStartSound);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_engineStartSound), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x060005AB RID: 1451 RVA: 0x0003743C File Offset: 0x0003563C
		// (set) Token: 0x060005AC RID: 1452 RVA: 0x00005D3F File Offset: 0x00003F3F
		public unsafe GameObject ObjectHolder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_ObjectHolder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_ObjectHolder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x060005AD RID: 1453 RVA: 0x0003746C File Offset: 0x0003566C
		// (set) Token: 0x060005AE RID: 1454 RVA: 0x00005D5E File Offset: 0x00003F5E
		public unsafe GameObject grannyCloseTrigger
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyCloseTrigger);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannyCloseTrigger), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x060005AF RID: 1455 RVA: 0x0003749C File Offset: 0x0003569C
		// (set) Token: 0x060005B0 RID: 1456 RVA: 0x00005D7D File Offset: 0x00003F7D
		public unsafe float howLongFollow
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_howLongFollow);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_howLongFollow)) = value;
			}
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x060005B1 RID: 1457 RVA: 0x000374C4 File Offset: 0x000356C4
		// (set) Token: 0x060005B2 RID: 1458 RVA: 0x00005D98 File Offset: 0x00003F98
		public unsafe float beforeHitTimer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_beforeHitTimer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_beforeHitTimer)) = value;
			}
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x060005B3 RID: 1459 RVA: 0x000374EC File Offset: 0x000356EC
		// (set) Token: 0x060005B4 RID: 1460 RVA: 0x00005DB3 File Offset: 0x00003FB3
		public unsafe bool playerStandBed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_playerStandBed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_playerStandBed)) = value;
			}
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x060005B5 RID: 1461 RVA: 0x00037514 File Offset: 0x00035714
		// (set) Token: 0x060005B6 RID: 1462 RVA: 0x00005DCE File Offset: 0x00003FCE
		public unsafe bool grannySkrattarPlayed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannySkrattarPlayed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_grannySkrattarPlayed)) = value;
			}
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x060005B7 RID: 1463 RVA: 0x0003753C File Offset: 0x0003573C
		// (set) Token: 0x060005B8 RID: 1464 RVA: 0x00005DE9 File Offset: 0x00003FE9
		public unsafe GameObject momSpiderHead
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_momSpiderHead);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny.NativeFieldInfoPtr_momSpiderHead), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000260 RID: 608
		private static readonly IntPtr NativeFieldInfoPtr_boneController;

		// Token: 0x04000261 RID: 609
		private static readonly IntPtr NativeFieldInfoPtr_myTransform;

		// Token: 0x04000262 RID: 610
		private static readonly IntPtr NativeFieldInfoPtr_grannyEye;

		// Token: 0x04000263 RID: 611
		private static readonly IntPtr NativeFieldInfoPtr_grannyLock;

		// Token: 0x04000264 RID: 612
		private static readonly IntPtr NativeFieldInfoPtr_target;

		// Token: 0x04000265 RID: 613
		private static readonly IntPtr NativeFieldInfoPtr_bedtargetTemp1;

		// Token: 0x04000266 RID: 614
		private static readonly IntPtr NativeFieldInfoPtr_bedtargetTemp2;

		// Token: 0x04000267 RID: 615
		private static readonly IntPtr NativeFieldInfoPtr_bedtargetTemp3;

		// Token: 0x04000268 RID: 616
		private static readonly IntPtr NativeFieldInfoPtr_coffintargetTemp4;

		// Token: 0x04000269 RID: 617
		private static readonly IntPtr NativeFieldInfoPtr_coffintargetTempBY;

		// Token: 0x0400026A RID: 618
		private static readonly IntPtr NativeFieldInfoPtr_cartargetTemp;

		// Token: 0x0400026B RID: 619
		private static readonly IntPtr NativeFieldInfoPtr_bedCam1;

		// Token: 0x0400026C RID: 620
		private static readonly IntPtr NativeFieldInfoPtr_bedCam2;

		// Token: 0x0400026D RID: 621
		private static readonly IntPtr NativeFieldInfoPtr_bedCam3;

		// Token: 0x0400026E RID: 622
		private static readonly IntPtr NativeFieldInfoPtr_coffinHead1;

		// Token: 0x0400026F RID: 623
		private static readonly IntPtr NativeFieldInfoPtr_coffinHead2;

		// Token: 0x04000270 RID: 624
		private static readonly IntPtr NativeFieldInfoPtr_carHead;

		// Token: 0x04000271 RID: 625
		private static readonly IntPtr NativeFieldInfoPtr_walkSpeed;

		// Token: 0x04000272 RID: 626
		private static readonly IntPtr NativeFieldInfoPtr_walkAnimSpeed;

		// Token: 0x04000273 RID: 627
		private static readonly IntPtr NativeFieldInfoPtr_grannysFollowSpeed;

		// Token: 0x04000274 RID: 628
		private static readonly IntPtr NativeFieldInfoPtr_grannysAnimFollowSpeed;

		// Token: 0x04000275 RID: 629
		private static readonly IntPtr NativeFieldInfoPtr_hidingUnderBed1;

		// Token: 0x04000276 RID: 630
		private static readonly IntPtr NativeFieldInfoPtr_hidingUnderBed2;

		// Token: 0x04000277 RID: 631
		private static readonly IntPtr NativeFieldInfoPtr_hidingUnderBed3;

		// Token: 0x04000278 RID: 632
		private static readonly IntPtr NativeFieldInfoPtr_hidingInCoffin4;

		// Token: 0x04000279 RID: 633
		private static readonly IntPtr NativeFieldInfoPtr_hidingInCoffinBY;

		// Token: 0x0400027A RID: 634
		private static readonly IntPtr NativeFieldInfoPtr_hidingInCar;

		// Token: 0x0400027B RID: 635
		private static readonly IntPtr NativeFieldInfoPtr_playerHiding;

		// Token: 0x0400027C RID: 636
		private static readonly IntPtr NativeFieldInfoPtr_playerInHole;

		// Token: 0x0400027D RID: 637
		private static readonly IntPtr NativeFieldInfoPtr_grannyInBastu;

		// Token: 0x0400027E RID: 638
		private static readonly IntPtr NativeFieldInfoPtr_bastuswitchOn;

		// Token: 0x0400027F RID: 639
		private static readonly IntPtr NativeFieldInfoPtr_bastuBomNere;

		// Token: 0x04000280 RID: 640
		private static readonly IntPtr NativeFieldInfoPtr_bastuTimeOff;

		// Token: 0x04000281 RID: 641
		private static readonly IntPtr NativeFieldInfoPtr_bastuTimer;

		// Token: 0x04000282 RID: 642
		private static readonly IntPtr NativeFieldInfoPtr_bastuDoorTimer;

		// Token: 0x04000283 RID: 643
		private static readonly IntPtr NativeFieldInfoPtr_bastuDoor;

		// Token: 0x04000284 RID: 644
		private static readonly IntPtr NativeFieldInfoPtr_bastuDoorCarv;

		// Token: 0x04000285 RID: 645
		private static readonly IntPtr NativeFieldInfoPtr_bastuBom;

		// Token: 0x04000286 RID: 646
		private static readonly IntPtr NativeFieldInfoPtr_StartbastuSafeTimer;

		// Token: 0x04000287 RID: 647
		private static readonly IntPtr NativeFieldInfoPtr_bastuSafeTimer;

		// Token: 0x04000288 RID: 648
		private static readonly IntPtr NativeFieldInfoPtr_player;

		// Token: 0x04000289 RID: 649
		private static readonly IntPtr NativeFieldInfoPtr_Player;

		// Token: 0x0400028A RID: 650
		private static readonly IntPtr NativeFieldInfoPtr_playerPos;

		// Token: 0x0400028B RID: 651
		private static readonly IntPtr NativeFieldInfoPtr_navComponent;

		// Token: 0x0400028C RID: 652
		private static readonly IntPtr NativeFieldInfoPtr_number;

		// Token: 0x0400028D RID: 653
		private static readonly IntPtr NativeFieldInfoPtr_speed;

		// Token: 0x0400028E RID: 654
		private static readonly IntPtr NativeFieldInfoPtr_nav1;

		// Token: 0x0400028F RID: 655
		private static readonly IntPtr NativeFieldInfoPtr_nav2;

		// Token: 0x04000290 RID: 656
		private static readonly IntPtr NativeFieldInfoPtr_nav3;

		// Token: 0x04000291 RID: 657
		private static readonly IntPtr NativeFieldInfoPtr_nav4;

		// Token: 0x04000292 RID: 658
		private static readonly IntPtr NativeFieldInfoPtr_nav5;

		// Token: 0x04000293 RID: 659
		private static readonly IntPtr NativeFieldInfoPtr_nav6;

		// Token: 0x04000294 RID: 660
		private static readonly IntPtr NativeFieldInfoPtr_nav7;

		// Token: 0x04000295 RID: 661
		private static readonly IntPtr NativeFieldInfoPtr_nav8;

		// Token: 0x04000296 RID: 662
		private static readonly IntPtr NativeFieldInfoPtr_nav9;

		// Token: 0x04000297 RID: 663
		private static readonly IntPtr NativeFieldInfoPtr_nav10;

		// Token: 0x04000298 RID: 664
		private static readonly IntPtr NativeFieldInfoPtr_nav11;

		// Token: 0x04000299 RID: 665
		private static readonly IntPtr NativeFieldInfoPtr_nav12;

		// Token: 0x0400029A RID: 666
		private static readonly IntPtr NativeFieldInfoPtr_nav13;

		// Token: 0x0400029B RID: 667
		private static readonly IntPtr NativeFieldInfoPtr_nav14;

		// Token: 0x0400029C RID: 668
		private static readonly IntPtr NativeFieldInfoPtr_nav15;

		// Token: 0x0400029D RID: 669
		private static readonly IntPtr NativeFieldInfoPtr_nav16;

		// Token: 0x0400029E RID: 670
		private static readonly IntPtr NativeFieldInfoPtr_seePlayer;

		// Token: 0x0400029F RID: 671
		private static readonly IntPtr NativeFieldInfoPtr_seePlayerTimer;

		// Token: 0x040002A0 RID: 672
		private static readonly IntPtr NativeFieldInfoPtr_offScreenDot;

		// Token: 0x040002A1 RID: 673
		private static readonly IntPtr NativeFieldInfoPtr_waypointStop;

		// Token: 0x040002A2 RID: 674
		private static readonly IntPtr NativeFieldInfoPtr_waypointStart;

		// Token: 0x040002A3 RID: 675
		private static readonly IntPtr NativeFieldInfoPtr_distanceWaypoint;

		// Token: 0x040002A4 RID: 676
		private static readonly IntPtr NativeFieldInfoPtr_distance;

		// Token: 0x040002A5 RID: 677
		private static readonly IntPtr NativeFieldInfoPtr_attackDistance;

		// Token: 0x040002A6 RID: 678
		private static readonly IntPtr NativeFieldInfoPtr_waypointWaitTime;

		// Token: 0x040002A7 RID: 679
		private static readonly IntPtr NativeFieldInfoPtr_timerOnOff;

		// Token: 0x040002A8 RID: 680
		private static readonly IntPtr NativeFieldInfoPtr_timer;

		// Token: 0x040002A9 RID: 681
		private static readonly IntPtr NativeFieldInfoPtr_timerSee;

		// Token: 0x040002AA RID: 682
		private static readonly IntPtr NativeFieldInfoPtr_timerSearch;

		// Token: 0x040002AB RID: 683
		private static readonly IntPtr NativeFieldInfoPtr_timerBed;

		// Token: 0x040002AC RID: 684
		private static readonly IntPtr NativeFieldInfoPtr_safeTimer;

		// Token: 0x040002AD RID: 685
		private static readonly IntPtr NativeFieldInfoPtr_safeTimerStandStill;

		// Token: 0x040002AE RID: 686
		private static readonly IntPtr NativeFieldInfoPtr_resetSafeTimer;

		// Token: 0x040002AF RID: 687
		private static readonly IntPtr NativeFieldInfoPtr_startTimerSearch;

		// Token: 0x040002B0 RID: 688
		private static readonly IntPtr NativeFieldInfoPtr_GrannySearching;

		// Token: 0x040002B1 RID: 689
		private static readonly IntPtr NativeFieldInfoPtr_GrannySearch;

		// Token: 0x040002B2 RID: 690
		private static readonly IntPtr NativeFieldInfoPtr_GrannyMoving;

		// Token: 0x040002B3 RID: 691
		private static readonly IntPtr NativeFieldInfoPtr_attackingPlayer;

		// Token: 0x040002B4 RID: 692
		private static readonly IntPtr NativeFieldInfoPtr_huntPlayer;

		// Token: 0x040002B5 RID: 693
		private static readonly IntPtr NativeFieldInfoPtr_grannyIsFollow;

		// Token: 0x040002B6 RID: 694
		private static readonly IntPtr NativeFieldInfoPtr_animationHolder;

		// Token: 0x040002B7 RID: 695
		private static readonly IntPtr NativeFieldInfoPtr_startWalk;

		// Token: 0x040002B8 RID: 696
		private static readonly IntPtr NativeFieldInfoPtr_stopWalk;

		// Token: 0x040002B9 RID: 697
		private static readonly IntPtr NativeFieldInfoPtr_startAttack;

		// Token: 0x040002BA RID: 698
		private static readonly IntPtr NativeFieldInfoPtr_grannyHearPlayer;

		// Token: 0x040002BB RID: 699
		private static readonly IntPtr NativeFieldInfoPtr_grannyHearObject;

		// Token: 0x040002BC RID: 700
		private static readonly IntPtr NativeFieldInfoPtr_playerHidingUnderBed;

		// Token: 0x040002BD RID: 701
		private static readonly IntPtr NativeFieldInfoPtr_playerHidingInCoffin;

		// Token: 0x040002BE RID: 702
		private static readonly IntPtr NativeFieldInfoPtr_playerHidingInCoffinBackyard;

		// Token: 0x040002BF RID: 703
		private static readonly IntPtr NativeFieldInfoPtr_playerHidingInCar;

		// Token: 0x040002C0 RID: 704
		private static readonly IntPtr NativeFieldInfoPtr_grannyStandBesideCar;

		// Token: 0x040002C1 RID: 705
		private static readonly IntPtr NativeFieldInfoPtr_grannyLookUnderBed;

		// Token: 0x040002C2 RID: 706
		private static readonly IntPtr NativeFieldInfoPtr_allBedButtons;

		// Token: 0x040002C3 RID: 707
		private static readonly IntPtr NativeFieldInfoPtr_playerGetCaught;

		// Token: 0x040002C4 RID: 708
		private static readonly IntPtr NativeFieldInfoPtr_PlayerEscaped;

		// Token: 0x040002C5 RID: 709
		private static readonly IntPtr NativeFieldInfoPtr_PlayerDead;

		// Token: 0x040002C6 RID: 710
		private static readonly IntPtr NativeFieldInfoPtr_checkInstansName;

		// Token: 0x040002C7 RID: 711
		private static readonly IntPtr NativeFieldInfoPtr_playerFallDeath;

		// Token: 0x040002C8 RID: 712
		private static readonly IntPtr NativeFieldInfoPtr_dontHitPlayer;

		// Token: 0x040002C9 RID: 713
		private static readonly IntPtr NativeFieldInfoPtr_doorRay;

		// Token: 0x040002CA RID: 714
		private static readonly IntPtr NativeFieldInfoPtr_checkGround;

		// Token: 0x040002CB RID: 715
		private static readonly IntPtr NativeFieldInfoPtr_seeClosedDoorTimer;

		// Token: 0x040002CC RID: 716
		private static readonly IntPtr NativeFieldInfoPtr_grannySeeDoor;

		// Token: 0x040002CD RID: 717
		private static readonly IntPtr NativeFieldInfoPtr_grannySeeLockedDoor;

		// Token: 0x040002CE RID: 718
		private static readonly IntPtr NativeFieldInfoPtr_stopSeeLockedDoor;

		// Token: 0x040002CF RID: 719
		private static readonly IntPtr NativeFieldInfoPtr_grannyNOTSeeDoor;

		// Token: 0x040002D0 RID: 720
		private static readonly IntPtr NativeFieldInfoPtr_gameController;

		// Token: 0x040002D1 RID: 721
		private static readonly IntPtr NativeFieldInfoPtr_playerCaughtLastTime;

		// Token: 0x040002D2 RID: 722
		private static readonly IntPtr NativeFieldInfoPtr_playerHukaKnapp;

		// Token: 0x040002D3 RID: 723
		private static readonly IntPtr NativeFieldInfoPtr_playerHukaKnappParent;

		// Token: 0x040002D4 RID: 724
		private static readonly IntPtr NativeFieldInfoPtr_optionButton;

		// Token: 0x040002D5 RID: 725
		private static readonly IntPtr NativeFieldInfoPtr_PlayerCoffinPos;

		// Token: 0x040002D6 RID: 726
		private static readonly IntPtr NativeFieldInfoPtr_PlayerCoffinBYPos;

		// Token: 0x040002D7 RID: 727
		private static readonly IntPtr NativeFieldInfoPtr_PlayerCarPos;

		// Token: 0x040002D8 RID: 728
		private static readonly IntPtr NativeFieldInfoPtr_coffinLock;

		// Token: 0x040002D9 RID: 729
		private static readonly IntPtr NativeFieldInfoPtr_coffinLockBY;

		// Token: 0x040002DA RID: 730
		private static readonly IntPtr NativeFieldInfoPtr_Spider;

		// Token: 0x040002DB RID: 731
		private static readonly IntPtr NativeFieldInfoPtr_bearTrap;

		// Token: 0x040002DC RID: 732
		private static readonly IntPtr NativeFieldInfoPtr_bearTrapOrganic;

		// Token: 0x040002DD RID: 733
		private static readonly IntPtr NativeFieldInfoPtr_bearTrapSP;

		// Token: 0x040002DE RID: 734
		private static readonly IntPtr NativeFieldInfoPtr_droppingBeartrap;

		// Token: 0x040002DF RID: 735
		private static readonly IntPtr NativeFieldInfoPtr_soundPlaying;

		// Token: 0x040002E0 RID: 736
		private static readonly IntPtr NativeFieldInfoPtr_soundHolder1;

		// Token: 0x040002E1 RID: 737
		private static readonly IntPtr NativeFieldInfoPtr_soundHolder2;

		// Token: 0x040002E2 RID: 738
		private static readonly IntPtr NativeFieldInfoPtr_soundHolder3;

		// Token: 0x040002E3 RID: 739
		private static readonly IntPtr NativeFieldInfoPtr_playerSounds;

		// Token: 0x040002E4 RID: 740
		private static readonly IntPtr NativeFieldInfoPtr_grannySounds;

		// Token: 0x040002E5 RID: 741
		private static readonly IntPtr NativeFieldInfoPtr_NPoints;

		// Token: 0x040002E6 RID: 742
		private static readonly IntPtr NativeFieldInfoPtr_seeStairs;

		// Token: 0x040002E7 RID: 743
		private static readonly IntPtr NativeFieldInfoPtr_hitByArrow;

		// Token: 0x040002E8 RID: 744
		private static readonly IntPtr NativeFieldInfoPtr_hitByGun;

		// Token: 0x040002E9 RID: 745
		private static readonly IntPtr NativeFieldInfoPtr_hitByCar;

		// Token: 0x040002EA RID: 746
		private static readonly IntPtr NativeFieldInfoPtr_hitByPepper;

		// Token: 0x040002EB RID: 747
		private static readonly IntPtr NativeFieldInfoPtr_hitByPepperStart;

		// Token: 0x040002EC RID: 748
		private static readonly IntPtr NativeFieldInfoPtr_freeze;

		// Token: 0x040002ED RID: 749
		private static readonly IntPtr NativeFieldInfoPtr_bastuKilled;

		// Token: 0x040002EE RID: 750
		private static readonly IntPtr NativeFieldInfoPtr_ragdollSpawn;

		// Token: 0x040002EF RID: 751
		private static readonly IntPtr NativeFieldInfoPtr_grannyRagdoll;

		// Token: 0x040002F0 RID: 752
		private static readonly IntPtr NativeFieldInfoPtr_grannyForceRagdoll;

		// Token: 0x040002F1 RID: 753
		private static readonly IntPtr NativeFieldInfoPtr_grannyFreezedoll;

		// Token: 0x040002F2 RID: 754
		private static readonly IntPtr NativeFieldInfoPtr_grannyDisaper;

		// Token: 0x040002F3 RID: 755
		private static readonly IntPtr NativeFieldInfoPtr_grannyGoneNormalText1;

		// Token: 0x040002F4 RID: 756
		private static readonly IntPtr NativeFieldInfoPtr_grannyGoneEasyText1;

		// Token: 0x040002F5 RID: 757
		private static readonly IntPtr NativeFieldInfoPtr_grannyGoneHardText1;

		// Token: 0x040002F6 RID: 758
		private static readonly IntPtr NativeFieldInfoPtr_grannyGoneExtremeText1;

		// Token: 0x040002F7 RID: 759
		private static readonly IntPtr NativeFieldInfoPtr_grannyGoneEasyShotText;

		// Token: 0x040002F8 RID: 760
		private static readonly IntPtr NativeFieldInfoPtr_grannyGoneNormalShotText;

		// Token: 0x040002F9 RID: 761
		private static readonly IntPtr NativeFieldInfoPtr_grannyGoneHardShotText;

		// Token: 0x040002FA RID: 762
		private static readonly IntPtr NativeFieldInfoPtr_grannyGoneExtremeShotText;

		// Token: 0x040002FB RID: 763
		private static readonly IntPtr NativeFieldInfoPtr_grannysVarSpeed;

		// Token: 0x040002FC RID: 764
		private static readonly IntPtr NativeFieldInfoPtr_grannysAnimSpeed;

		// Token: 0x040002FD RID: 765
		private static readonly IntPtr NativeFieldInfoPtr_turnFacePlayer;

		// Token: 0x040002FE RID: 766
		private static readonly IntPtr NativeFieldInfoPtr_playerInPrison;

		// Token: 0x040002FF RID: 767
		private static readonly IntPtr NativeFieldInfoPtr_prisondoorClosed;

		// Token: 0x04000300 RID: 768
		private static readonly IntPtr NativeFieldInfoPtr_playerNearGranny;

		// Token: 0x04000301 RID: 769
		private static readonly IntPtr NativeFieldInfoPtr_GrannyGonnaSmack;

		// Token: 0x04000302 RID: 770
		private static readonly IntPtr NativeFieldInfoPtr_playerHaveTeddy;

		// Token: 0x04000303 RID: 771
		private static readonly IntPtr NativeFieldInfoPtr_spiderIsDead;

		// Token: 0x04000304 RID: 772
		private static readonly IntPtr NativeFieldInfoPtr_playerStartCar;

		// Token: 0x04000305 RID: 773
		private static readonly IntPtr NativeFieldInfoPtr_grannyEyeColorTimerOn;

		// Token: 0x04000306 RID: 774
		private static readonly IntPtr NativeFieldInfoPtr_grannyEyeColorTimer;

		// Token: 0x04000307 RID: 775
		private static readonly IntPtr NativeFieldInfoPtr_blindTimer;

		// Token: 0x04000308 RID: 776
		private static readonly IntPtr NativeFieldInfoPtr_grannyPepperReact;

		// Token: 0x04000309 RID: 777
		private static readonly IntPtr NativeFieldInfoPtr_grannyEyeColor;

		// Token: 0x0400030A RID: 778
		private static readonly IntPtr NativeFieldInfoPtr_teddyMusicHolder;

		// Token: 0x0400030B RID: 779
		private static readonly IntPtr NativeFieldInfoPtr_GrannyHuntMusicHolderNightmare;

		// Token: 0x0400030C RID: 780
		private static readonly IntPtr NativeFieldInfoPtr_GrannyHuntMusicHolder;

		// Token: 0x0400030D RID: 781
		private static readonly IntPtr NativeFieldInfoPtr_startCarButton;

		// Token: 0x0400030E RID: 782
		private static readonly IntPtr NativeFieldInfoPtr_forwardButton;

		// Token: 0x0400030F RID: 783
		private static readonly IntPtr NativeFieldInfoPtr_reverseButton;

		// Token: 0x04000310 RID: 784
		private static readonly IntPtr NativeFieldInfoPtr_engineOnSound;

		// Token: 0x04000311 RID: 785
		private static readonly IntPtr NativeFieldInfoPtr_engineOffSound;

		// Token: 0x04000312 RID: 786
		private static readonly IntPtr NativeFieldInfoPtr_engineStartSound;

		// Token: 0x04000313 RID: 787
		private static readonly IntPtr NativeFieldInfoPtr_ObjectHolder;

		// Token: 0x04000314 RID: 788
		private static readonly IntPtr NativeFieldInfoPtr_grannyCloseTrigger;

		// Token: 0x04000315 RID: 789
		private static readonly IntPtr NativeFieldInfoPtr_howLongFollow;

		// Token: 0x04000316 RID: 790
		private static readonly IntPtr NativeFieldInfoPtr_beforeHitTimer;

		// Token: 0x04000317 RID: 791
		private static readonly IntPtr NativeFieldInfoPtr_playerStandBed;

		// Token: 0x04000318 RID: 792
		private static readonly IntPtr NativeFieldInfoPtr_grannySkrattarPlayed;

		// Token: 0x04000319 RID: 793
		private static readonly IntPtr NativeFieldInfoPtr_momSpiderHead;

		// Token: 0x0400031A RID: 794
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Virtual_New_Void_0;

		// Token: 0x0400031B RID: 795
		private static readonly IntPtr NativeMethodInfoPtr_FixedUpdate_Public_Virtual_New_Void_0;

		// Token: 0x0400031C RID: 796
		private static readonly IntPtr NativeMethodInfoPtr_grannyHitByPepper_Public_Virtual_New_Void_0;

		// Token: 0x0400031D RID: 797
		private static readonly IntPtr NativeMethodInfoPtr_pepperAnimDone_Public_Virtual_New_Void_0;

		// Token: 0x0400031E RID: 798
		private static readonly IntPtr NativeMethodInfoPtr_grannyHitByArrow_Public_Virtual_New_IEnumerator_0;

		// Token: 0x0400031F RID: 799
		private static readonly IntPtr NativeMethodInfoPtr_grannyHitByCar_Public_Virtual_New_Void_0;

		// Token: 0x04000320 RID: 800
		private static readonly IntPtr NativeMethodInfoPtr_grannyHitByGun_Public_Virtual_New_Void_0;

		// Token: 0x04000321 RID: 801
		private static readonly IntPtr NativeMethodInfoPtr_grannyFreeze_Public_Virtual_New_IEnumerator_0;

		// Token: 0x04000322 RID: 802
		private static readonly IntPtr NativeMethodInfoPtr_dropBearTrap_Public_Virtual_New_IEnumerator_0;

		// Token: 0x04000323 RID: 803
		private static readonly IntPtr NativeMethodInfoPtr_OnTriggerStay_Public_Virtual_New_Void_Collider_0;

		// Token: 0x04000324 RID: 804
		private static readonly IntPtr NativeMethodInfoPtr_OnTriggerExit_Public_Virtual_New_Void_Collider_0;

		// Token: 0x04000325 RID: 805
		private static readonly IntPtr NativeMethodInfoPtr_GrannyDecisions_Public_Virtual_New_Void_0;

		// Token: 0x04000326 RID: 806
		private static readonly IntPtr NativeMethodInfoPtr_facePlayer_Public_Virtual_New_Void_0;

		// Token: 0x04000327 RID: 807
		private static readonly IntPtr NativeMethodInfoPtr_facePlayerBed_Public_Virtual_New_Void_0;

		// Token: 0x04000328 RID: 808
		private static readonly IntPtr NativeMethodInfoPtr_Playercaught_Public_Virtual_New_IEnumerator_0;

		// Token: 0x04000329 RID: 809
		private static readonly IntPtr NativeMethodInfoPtr_followPlayer_Public_Virtual_New_Void_0;

		// Token: 0x0400032A RID: 810
		private static readonly IntPtr NativeMethodInfoPtr_newNav_Public_Virtual_New_Void_0;

		// Token: 0x0400032B RID: 811
		private static readonly IntPtr NativeMethodInfoPtr_disableHeadFollow_Public_Void_0;

		// Token: 0x0400032C RID: 812
		private static readonly IntPtr NativeMethodInfoPtr_resetLockedDoorSee_Public_Virtual_New_IEnumerator_0;

		// Token: 0x0400032D RID: 813
		private static readonly IntPtr NativeMethodInfoPtr_cleaning_Public_Virtual_New_Void_0;

		// Token: 0x0400032E RID: 814
		private static readonly IntPtr NativeMethodInfoPtr_disableOnlyHeadFollow_Public_Void_0;

		// Token: 0x0400032F RID: 815
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000284 RID: 644
		[ObfuscatedName("EnemyAIGranny+<grannyHitByArrow>d__190")]
		public sealed class _grannyHitByArrow_d__190 : global::Il2CppSystem.Object
		{
			// Token: 0x060034AF RID: 13487 RVA: 0x000C2918 File Offset: 0x000C0B18
			// Note: this type is marked as 'beforefieldinit'.
			static _grannyHitByArrow_d__190()
			{
				Il2CppClassPointerStore<EnemyAIGranny._grannyHitByArrow_d__190>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "<grannyHitByArrow>d__190");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EnemyAIGranny._grannyHitByArrow_d__190>.NativeClassPtr);
				EnemyAIGranny._grannyHitByArrow_d__190.NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny._grannyHitByArrow_d__190>.NativeClassPtr, "<>1__state");
				EnemyAIGranny._grannyHitByArrow_d__190.NativeFieldInfoPtr___2__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny._grannyHitByArrow_d__190>.NativeClassPtr, "<>2__current");
				EnemyAIGranny._grannyHitByArrow_d__190.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny._grannyHitByArrow_d__190>.NativeClassPtr, "<>4__this");
				EnemyAIGranny._grannyHitByArrow_d__190.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny._grannyHitByArrow_d__190>.NativeClassPtr, 100663697);
				EnemyAIGranny._grannyHitByArrow_d__190.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny._grannyHitByArrow_d__190>.NativeClassPtr, 100663698);
				EnemyAIGranny._grannyHitByArrow_d__190.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny._grannyHitByArrow_d__190>.NativeClassPtr, 100663699);
				EnemyAIGranny._grannyHitByArrow_d__190.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny._grannyHitByArrow_d__190>.NativeClassPtr, 100663700);
				EnemyAIGranny._grannyHitByArrow_d__190.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny._grannyHitByArrow_d__190>.NativeClassPtr, 100663701);
				EnemyAIGranny._grannyHitByArrow_d__190.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny._grannyHitByArrow_d__190>.NativeClassPtr, 100663702);
			}

			// Token: 0x060034B0 RID: 13488 RVA: 0x000C29F8 File Offset: 0x000C0BF8
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 3981, RefRangeEnd = 3992, XrefRangeStart = 3981, XrefRangeEnd = 3992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _grannyHitByArrow_d__190(int <>1__state)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EnemyAIGranny._grannyHitByArrow_d__190>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref <>1__state;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnemyAIGranny._grannyHitByArrow_d__190.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060034B1 RID: 13489 RVA: 0x000C2A40 File Offset: 0x000C0C40
			[CallerCount(2694)]
			[CachedScanResults(RefRangeStart = 1239, RefRangeEnd = 3933, XrefRangeStart = 1239, XrefRangeEnd = 3933, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnemyAIGranny._grannyHitByArrow_d__190.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060034B2 RID: 13490 RVA: 0x000C2A74 File Offset: 0x000C0C74
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 24788, XrefRangeEnd = 24840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnemyAIGranny._grannyHitByArrow_d__190.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x1700126B RID: 4715
			// (get) Token: 0x060034B3 RID: 13491 RVA: 0x000C2AB0 File Offset: 0x000C0CB0
			public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnemyAIGranny._grannyHitByArrow_d__190.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060034B4 RID: 13492 RVA: 0x000C2AF0 File Offset: 0x000C0CF0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 24840, XrefRangeEnd = 24846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnemyAIGranny._grannyHitByArrow_d__190.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700126C RID: 4716
			// (get) Token: 0x060034B5 RID: 13493 RVA: 0x000C2B24 File Offset: 0x000C0D24
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnemyAIGranny._grannyHitByArrow_d__190.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060034B6 RID: 13494 RVA: 0x00022375 File Offset: 0x00020575
			public _grannyHitByArrow_d__190(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17001268 RID: 4712
			// (get) Token: 0x060034B7 RID: 13495 RVA: 0x000C2B64 File Offset: 0x000C0D64
			// (set) Token: 0x060034B8 RID: 13496 RVA: 0x0002237E File Offset: 0x0002057E
			public unsafe int __1__state
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny._grannyHitByArrow_d__190.NativeFieldInfoPtr___1__state);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny._grannyHitByArrow_d__190.NativeFieldInfoPtr___1__state)) = value;
				}
			}

			// Token: 0x17001269 RID: 4713
			// (get) Token: 0x060034B9 RID: 13497 RVA: 0x000C2B8C File Offset: 0x000C0D8C
			// (set) Token: 0x060034BA RID: 13498 RVA: 0x00022399 File Offset: 0x00020599
			public unsafe global::Il2CppSystem.Object __2__current
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny._grannyHitByArrow_d__190.NativeFieldInfoPtr___2__current);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny._grannyHitByArrow_d__190.NativeFieldInfoPtr___2__current), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700126A RID: 4714
			// (get) Token: 0x060034BB RID: 13499 RVA: 0x000C2BBC File Offset: 0x000C0DBC
			// (set) Token: 0x060034BC RID: 13500 RVA: 0x000223B8 File Offset: 0x000205B8
			public unsafe EnemyAIGranny __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny._grannyHitByArrow_d__190.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<EnemyAIGranny>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny._grannyHitByArrow_d__190.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001F0A RID: 7946
			private static readonly IntPtr NativeFieldInfoPtr___1__state;

			// Token: 0x04001F0B RID: 7947
			private static readonly IntPtr NativeFieldInfoPtr___2__current;

			// Token: 0x04001F0C RID: 7948
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x04001F0D RID: 7949
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04001F0E RID: 7950
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04001F0F RID: 7951
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04001F10 RID: 7952
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04001F11 RID: 7953
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04001F12 RID: 7954
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}

		// Token: 0x02000285 RID: 645
		[ObfuscatedName("EnemyAIGranny+<grannyFreeze>d__193")]
		public sealed class _grannyFreeze_d__193 : global::Il2CppSystem.Object
		{
			// Token: 0x060034BD RID: 13501 RVA: 0x000C2BEC File Offset: 0x000C0DEC
			// Note: this type is marked as 'beforefieldinit'.
			static _grannyFreeze_d__193()
			{
				Il2CppClassPointerStore<EnemyAIGranny._grannyFreeze_d__193>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "<grannyFreeze>d__193");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EnemyAIGranny._grannyFreeze_d__193>.NativeClassPtr);
				EnemyAIGranny._grannyFreeze_d__193.NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny._grannyFreeze_d__193>.NativeClassPtr, "<>1__state");
				EnemyAIGranny._grannyFreeze_d__193.NativeFieldInfoPtr___2__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny._grannyFreeze_d__193>.NativeClassPtr, "<>2__current");
				EnemyAIGranny._grannyFreeze_d__193.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny._grannyFreeze_d__193>.NativeClassPtr, "<>4__this");
				EnemyAIGranny._grannyFreeze_d__193.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny._grannyFreeze_d__193>.NativeClassPtr, 100663703);
				EnemyAIGranny._grannyFreeze_d__193.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny._grannyFreeze_d__193>.NativeClassPtr, 100663704);
				EnemyAIGranny._grannyFreeze_d__193.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny._grannyFreeze_d__193>.NativeClassPtr, 100663705);
				EnemyAIGranny._grannyFreeze_d__193.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny._grannyFreeze_d__193>.NativeClassPtr, 100663706);
				EnemyAIGranny._grannyFreeze_d__193.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny._grannyFreeze_d__193>.NativeClassPtr, 100663707);
				EnemyAIGranny._grannyFreeze_d__193.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny._grannyFreeze_d__193>.NativeClassPtr, 100663708);
			}

			// Token: 0x060034BE RID: 13502 RVA: 0x000C2CCC File Offset: 0x000C0ECC
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 3981, RefRangeEnd = 3992, XrefRangeStart = 3981, XrefRangeEnd = 3992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _grannyFreeze_d__193(int <>1__state)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EnemyAIGranny._grannyFreeze_d__193>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref <>1__state;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnemyAIGranny._grannyFreeze_d__193.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060034BF RID: 13503 RVA: 0x000C2D14 File Offset: 0x000C0F14
			[CallerCount(2694)]
			[CachedScanResults(RefRangeStart = 1239, RefRangeEnd = 3933, XrefRangeStart = 1239, XrefRangeEnd = 3933, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnemyAIGranny._grannyFreeze_d__193.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060034C0 RID: 13504 RVA: 0x000C2D48 File Offset: 0x000C0F48
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 24846, XrefRangeEnd = 24898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnemyAIGranny._grannyFreeze_d__193.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x17001270 RID: 4720
			// (get) Token: 0x060034C1 RID: 13505 RVA: 0x000C2D84 File Offset: 0x000C0F84
			public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnemyAIGranny._grannyFreeze_d__193.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060034C2 RID: 13506 RVA: 0x000C2DC4 File Offset: 0x000C0FC4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 24898, XrefRangeEnd = 24904, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnemyAIGranny._grannyFreeze_d__193.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17001271 RID: 4721
			// (get) Token: 0x060034C3 RID: 13507 RVA: 0x000C2DF8 File Offset: 0x000C0FF8
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnemyAIGranny._grannyFreeze_d__193.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060034C4 RID: 13508 RVA: 0x000223D7 File Offset: 0x000205D7
			public _grannyFreeze_d__193(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700126D RID: 4717
			// (get) Token: 0x060034C5 RID: 13509 RVA: 0x000C2E38 File Offset: 0x000C1038
			// (set) Token: 0x060034C6 RID: 13510 RVA: 0x000223E0 File Offset: 0x000205E0
			public unsafe int __1__state
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny._grannyFreeze_d__193.NativeFieldInfoPtr___1__state);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny._grannyFreeze_d__193.NativeFieldInfoPtr___1__state)) = value;
				}
			}

			// Token: 0x1700126E RID: 4718
			// (get) Token: 0x060034C7 RID: 13511 RVA: 0x000C2E60 File Offset: 0x000C1060
			// (set) Token: 0x060034C8 RID: 13512 RVA: 0x000223FB File Offset: 0x000205FB
			public unsafe global::Il2CppSystem.Object __2__current
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny._grannyFreeze_d__193.NativeFieldInfoPtr___2__current);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny._grannyFreeze_d__193.NativeFieldInfoPtr___2__current), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700126F RID: 4719
			// (get) Token: 0x060034C9 RID: 13513 RVA: 0x000C2E90 File Offset: 0x000C1090
			// (set) Token: 0x060034CA RID: 13514 RVA: 0x0002241A File Offset: 0x0002061A
			public unsafe EnemyAIGranny __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny._grannyFreeze_d__193.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<EnemyAIGranny>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny._grannyFreeze_d__193.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001F13 RID: 7955
			private static readonly IntPtr NativeFieldInfoPtr___1__state;

			// Token: 0x04001F14 RID: 7956
			private static readonly IntPtr NativeFieldInfoPtr___2__current;

			// Token: 0x04001F15 RID: 7957
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x04001F16 RID: 7958
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04001F17 RID: 7959
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04001F18 RID: 7960
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04001F19 RID: 7961
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04001F1A RID: 7962
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04001F1B RID: 7963
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}

		// Token: 0x02000286 RID: 646
		[ObfuscatedName("EnemyAIGranny+<dropBearTrap>d__194")]
		public sealed class _dropBearTrap_d__194 : global::Il2CppSystem.Object
		{
			// Token: 0x060034CB RID: 13515 RVA: 0x000C2EC0 File Offset: 0x000C10C0
			// Note: this type is marked as 'beforefieldinit'.
			static _dropBearTrap_d__194()
			{
				Il2CppClassPointerStore<EnemyAIGranny._dropBearTrap_d__194>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "<dropBearTrap>d__194");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EnemyAIGranny._dropBearTrap_d__194>.NativeClassPtr);
				EnemyAIGranny._dropBearTrap_d__194.NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny._dropBearTrap_d__194>.NativeClassPtr, "<>1__state");
				EnemyAIGranny._dropBearTrap_d__194.NativeFieldInfoPtr___2__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny._dropBearTrap_d__194>.NativeClassPtr, "<>2__current");
				EnemyAIGranny._dropBearTrap_d__194.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny._dropBearTrap_d__194>.NativeClassPtr, "<>4__this");
				EnemyAIGranny._dropBearTrap_d__194.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny._dropBearTrap_d__194>.NativeClassPtr, 100663709);
				EnemyAIGranny._dropBearTrap_d__194.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny._dropBearTrap_d__194>.NativeClassPtr, 100663710);
				EnemyAIGranny._dropBearTrap_d__194.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny._dropBearTrap_d__194>.NativeClassPtr, 100663711);
				EnemyAIGranny._dropBearTrap_d__194.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny._dropBearTrap_d__194>.NativeClassPtr, 100663712);
				EnemyAIGranny._dropBearTrap_d__194.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny._dropBearTrap_d__194>.NativeClassPtr, 100663713);
				EnemyAIGranny._dropBearTrap_d__194.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny._dropBearTrap_d__194>.NativeClassPtr, 100663714);
			}

			// Token: 0x060034CC RID: 13516 RVA: 0x000C2FA0 File Offset: 0x000C11A0
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 3981, RefRangeEnd = 3992, XrefRangeStart = 3981, XrefRangeEnd = 3992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _dropBearTrap_d__194(int <>1__state)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EnemyAIGranny._dropBearTrap_d__194>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref <>1__state;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnemyAIGranny._dropBearTrap_d__194.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060034CD RID: 13517 RVA: 0x000C2FE8 File Offset: 0x000C11E8
			[CallerCount(2694)]
			[CachedScanResults(RefRangeStart = 1239, RefRangeEnd = 3933, XrefRangeStart = 1239, XrefRangeEnd = 3933, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnemyAIGranny._dropBearTrap_d__194.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060034CE RID: 13518 RVA: 0x000C301C File Offset: 0x000C121C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 24904, XrefRangeEnd = 24937, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnemyAIGranny._dropBearTrap_d__194.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x17001275 RID: 4725
			// (get) Token: 0x060034CF RID: 13519 RVA: 0x000C3058 File Offset: 0x000C1258
			public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnemyAIGranny._dropBearTrap_d__194.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060034D0 RID: 13520 RVA: 0x000C3098 File Offset: 0x000C1298
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 24937, XrefRangeEnd = 24943, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnemyAIGranny._dropBearTrap_d__194.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17001276 RID: 4726
			// (get) Token: 0x060034D1 RID: 13521 RVA: 0x000C30CC File Offset: 0x000C12CC
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnemyAIGranny._dropBearTrap_d__194.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060034D2 RID: 13522 RVA: 0x00022439 File Offset: 0x00020639
			public _dropBearTrap_d__194(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17001272 RID: 4722
			// (get) Token: 0x060034D3 RID: 13523 RVA: 0x000C310C File Offset: 0x000C130C
			// (set) Token: 0x060034D4 RID: 13524 RVA: 0x00022442 File Offset: 0x00020642
			public unsafe int __1__state
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny._dropBearTrap_d__194.NativeFieldInfoPtr___1__state);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny._dropBearTrap_d__194.NativeFieldInfoPtr___1__state)) = value;
				}
			}

			// Token: 0x17001273 RID: 4723
			// (get) Token: 0x060034D5 RID: 13525 RVA: 0x000C3134 File Offset: 0x000C1334
			// (set) Token: 0x060034D6 RID: 13526 RVA: 0x0002245D File Offset: 0x0002065D
			public unsafe global::Il2CppSystem.Object __2__current
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny._dropBearTrap_d__194.NativeFieldInfoPtr___2__current);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny._dropBearTrap_d__194.NativeFieldInfoPtr___2__current), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001274 RID: 4724
			// (get) Token: 0x060034D7 RID: 13527 RVA: 0x000C3164 File Offset: 0x000C1364
			// (set) Token: 0x060034D8 RID: 13528 RVA: 0x0002247C File Offset: 0x0002067C
			public unsafe EnemyAIGranny __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny._dropBearTrap_d__194.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<EnemyAIGranny>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny._dropBearTrap_d__194.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001F1C RID: 7964
			private static readonly IntPtr NativeFieldInfoPtr___1__state;

			// Token: 0x04001F1D RID: 7965
			private static readonly IntPtr NativeFieldInfoPtr___2__current;

			// Token: 0x04001F1E RID: 7966
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x04001F1F RID: 7967
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04001F20 RID: 7968
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04001F21 RID: 7969
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04001F22 RID: 7970
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04001F23 RID: 7971
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04001F24 RID: 7972
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}

		// Token: 0x02000287 RID: 647
		[ObfuscatedName("EnemyAIGranny+<Playercaught>d__200")]
		public sealed class _Playercaught_d__200 : global::Il2CppSystem.Object
		{
			// Token: 0x060034D9 RID: 13529 RVA: 0x000C3194 File Offset: 0x000C1394
			// Note: this type is marked as 'beforefieldinit'.
			static _Playercaught_d__200()
			{
				Il2CppClassPointerStore<EnemyAIGranny._Playercaught_d__200>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "<Playercaught>d__200");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EnemyAIGranny._Playercaught_d__200>.NativeClassPtr);
				EnemyAIGranny._Playercaught_d__200.NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny._Playercaught_d__200>.NativeClassPtr, "<>1__state");
				EnemyAIGranny._Playercaught_d__200.NativeFieldInfoPtr___2__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny._Playercaught_d__200>.NativeClassPtr, "<>2__current");
				EnemyAIGranny._Playercaught_d__200.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny._Playercaught_d__200>.NativeClassPtr, "<>4__this");
				EnemyAIGranny._Playercaught_d__200.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny._Playercaught_d__200>.NativeClassPtr, 100663715);
				EnemyAIGranny._Playercaught_d__200.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny._Playercaught_d__200>.NativeClassPtr, 100663716);
				EnemyAIGranny._Playercaught_d__200.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny._Playercaught_d__200>.NativeClassPtr, 100663717);
				EnemyAIGranny._Playercaught_d__200.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny._Playercaught_d__200>.NativeClassPtr, 100663718);
				EnemyAIGranny._Playercaught_d__200.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny._Playercaught_d__200>.NativeClassPtr, 100663719);
				EnemyAIGranny._Playercaught_d__200.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny._Playercaught_d__200>.NativeClassPtr, 100663720);
			}

			// Token: 0x060034DA RID: 13530 RVA: 0x000C3274 File Offset: 0x000C1474
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 3981, RefRangeEnd = 3992, XrefRangeStart = 3981, XrefRangeEnd = 3992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _Playercaught_d__200(int <>1__state)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EnemyAIGranny._Playercaught_d__200>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref <>1__state;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnemyAIGranny._Playercaught_d__200.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060034DB RID: 13531 RVA: 0x000C32BC File Offset: 0x000C14BC
			[CallerCount(2694)]
			[CachedScanResults(RefRangeStart = 1239, RefRangeEnd = 3933, XrefRangeStart = 1239, XrefRangeEnd = 3933, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnemyAIGranny._Playercaught_d__200.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060034DC RID: 13532 RVA: 0x000C32F0 File Offset: 0x000C14F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 24943, XrefRangeEnd = 25342, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnemyAIGranny._Playercaught_d__200.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x1700127A RID: 4730
			// (get) Token: 0x060034DD RID: 13533 RVA: 0x000C332C File Offset: 0x000C152C
			public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnemyAIGranny._Playercaught_d__200.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060034DE RID: 13534 RVA: 0x000C336C File Offset: 0x000C156C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 25342, XrefRangeEnd = 25348, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnemyAIGranny._Playercaught_d__200.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700127B RID: 4731
			// (get) Token: 0x060034DF RID: 13535 RVA: 0x000C33A0 File Offset: 0x000C15A0
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnemyAIGranny._Playercaught_d__200.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060034E0 RID: 13536 RVA: 0x0002249B File Offset: 0x0002069B
			public _Playercaught_d__200(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17001277 RID: 4727
			// (get) Token: 0x060034E1 RID: 13537 RVA: 0x000C33E0 File Offset: 0x000C15E0
			// (set) Token: 0x060034E2 RID: 13538 RVA: 0x000224A4 File Offset: 0x000206A4
			public unsafe int __1__state
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny._Playercaught_d__200.NativeFieldInfoPtr___1__state);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny._Playercaught_d__200.NativeFieldInfoPtr___1__state)) = value;
				}
			}

			// Token: 0x17001278 RID: 4728
			// (get) Token: 0x060034E3 RID: 13539 RVA: 0x000C3408 File Offset: 0x000C1608
			// (set) Token: 0x060034E4 RID: 13540 RVA: 0x000224BF File Offset: 0x000206BF
			public unsafe global::Il2CppSystem.Object __2__current
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny._Playercaught_d__200.NativeFieldInfoPtr___2__current);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny._Playercaught_d__200.NativeFieldInfoPtr___2__current), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001279 RID: 4729
			// (get) Token: 0x060034E5 RID: 13541 RVA: 0x000C3438 File Offset: 0x000C1638
			// (set) Token: 0x060034E6 RID: 13542 RVA: 0x000224DE File Offset: 0x000206DE
			public unsafe EnemyAIGranny __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny._Playercaught_d__200.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<EnemyAIGranny>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny._Playercaught_d__200.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001F25 RID: 7973
			private static readonly IntPtr NativeFieldInfoPtr___1__state;

			// Token: 0x04001F26 RID: 7974
			private static readonly IntPtr NativeFieldInfoPtr___2__current;

			// Token: 0x04001F27 RID: 7975
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x04001F28 RID: 7976
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04001F29 RID: 7977
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04001F2A RID: 7978
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04001F2B RID: 7979
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04001F2C RID: 7980
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04001F2D RID: 7981
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}

		// Token: 0x02000288 RID: 648
		[ObfuscatedName("EnemyAIGranny+<resetLockedDoorSee>d__204")]
		public sealed class _resetLockedDoorSee_d__204 : global::Il2CppSystem.Object
		{
			// Token: 0x060034E7 RID: 13543 RVA: 0x000C3468 File Offset: 0x000C1668
			// Note: this type is marked as 'beforefieldinit'.
			static _resetLockedDoorSee_d__204()
			{
				Il2CppClassPointerStore<EnemyAIGranny._resetLockedDoorSee_d__204>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EnemyAIGranny>.NativeClassPtr, "<resetLockedDoorSee>d__204");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EnemyAIGranny._resetLockedDoorSee_d__204>.NativeClassPtr);
				EnemyAIGranny._resetLockedDoorSee_d__204.NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny._resetLockedDoorSee_d__204>.NativeClassPtr, "<>1__state");
				EnemyAIGranny._resetLockedDoorSee_d__204.NativeFieldInfoPtr___2__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny._resetLockedDoorSee_d__204>.NativeClassPtr, "<>2__current");
				EnemyAIGranny._resetLockedDoorSee_d__204.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnemyAIGranny._resetLockedDoorSee_d__204>.NativeClassPtr, "<>4__this");
				EnemyAIGranny._resetLockedDoorSee_d__204.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny._resetLockedDoorSee_d__204>.NativeClassPtr, 100663721);
				EnemyAIGranny._resetLockedDoorSee_d__204.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny._resetLockedDoorSee_d__204>.NativeClassPtr, 100663722);
				EnemyAIGranny._resetLockedDoorSee_d__204.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny._resetLockedDoorSee_d__204>.NativeClassPtr, 100663723);
				EnemyAIGranny._resetLockedDoorSee_d__204.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny._resetLockedDoorSee_d__204>.NativeClassPtr, 100663724);
				EnemyAIGranny._resetLockedDoorSee_d__204.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny._resetLockedDoorSee_d__204>.NativeClassPtr, 100663725);
				EnemyAIGranny._resetLockedDoorSee_d__204.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnemyAIGranny._resetLockedDoorSee_d__204>.NativeClassPtr, 100663726);
			}

			// Token: 0x060034E8 RID: 13544 RVA: 0x000C3548 File Offset: 0x000C1748
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 3981, RefRangeEnd = 3992, XrefRangeStart = 3981, XrefRangeEnd = 3992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _resetLockedDoorSee_d__204(int <>1__state)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EnemyAIGranny._resetLockedDoorSee_d__204>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref <>1__state;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnemyAIGranny._resetLockedDoorSee_d__204.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060034E9 RID: 13545 RVA: 0x000C3590 File Offset: 0x000C1790
			[CallerCount(2694)]
			[CachedScanResults(RefRangeStart = 1239, RefRangeEnd = 3933, XrefRangeStart = 1239, XrefRangeEnd = 3933, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnemyAIGranny._resetLockedDoorSee_d__204.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060034EA RID: 13546 RVA: 0x000C35C4 File Offset: 0x000C17C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 25348, XrefRangeEnd = 25352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnemyAIGranny._resetLockedDoorSee_d__204.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x1700127F RID: 4735
			// (get) Token: 0x060034EB RID: 13547 RVA: 0x000C3600 File Offset: 0x000C1800
			public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnemyAIGranny._resetLockedDoorSee_d__204.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060034EC RID: 13548 RVA: 0x000C3640 File Offset: 0x000C1840
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 25352, XrefRangeEnd = 25358, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnemyAIGranny._resetLockedDoorSee_d__204.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17001280 RID: 4736
			// (get) Token: 0x060034ED RID: 13549 RVA: 0x000C3674 File Offset: 0x000C1874
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnemyAIGranny._resetLockedDoorSee_d__204.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060034EE RID: 13550 RVA: 0x000224FD File Offset: 0x000206FD
			public _resetLockedDoorSee_d__204(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700127C RID: 4732
			// (get) Token: 0x060034EF RID: 13551 RVA: 0x000C36B4 File Offset: 0x000C18B4
			// (set) Token: 0x060034F0 RID: 13552 RVA: 0x00022506 File Offset: 0x00020706
			public unsafe int __1__state
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny._resetLockedDoorSee_d__204.NativeFieldInfoPtr___1__state);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny._resetLockedDoorSee_d__204.NativeFieldInfoPtr___1__state)) = value;
				}
			}

			// Token: 0x1700127D RID: 4733
			// (get) Token: 0x060034F1 RID: 13553 RVA: 0x000C36DC File Offset: 0x000C18DC
			// (set) Token: 0x060034F2 RID: 13554 RVA: 0x00022521 File Offset: 0x00020721
			public unsafe global::Il2CppSystem.Object __2__current
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny._resetLockedDoorSee_d__204.NativeFieldInfoPtr___2__current);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny._resetLockedDoorSee_d__204.NativeFieldInfoPtr___2__current), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700127E RID: 4734
			// (get) Token: 0x060034F3 RID: 13555 RVA: 0x000C370C File Offset: 0x000C190C
			// (set) Token: 0x060034F4 RID: 13556 RVA: 0x00022540 File Offset: 0x00020740
			public unsafe EnemyAIGranny __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny._resetLockedDoorSee_d__204.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<EnemyAIGranny>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnemyAIGranny._resetLockedDoorSee_d__204.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001F2E RID: 7982
			private static readonly IntPtr NativeFieldInfoPtr___1__state;

			// Token: 0x04001F2F RID: 7983
			private static readonly IntPtr NativeFieldInfoPtr___2__current;

			// Token: 0x04001F30 RID: 7984
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x04001F31 RID: 7985
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04001F32 RID: 7986
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04001F33 RID: 7987
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04001F34 RID: 7988
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04001F35 RID: 7989
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04001F36 RID: 7990
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}

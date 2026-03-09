# Changelog
--------------------------------------------
**0.8.2**  
Release date : 2023/11/11
### Changed
- None
### Added
- Add RMSSD of HRV interface
### Removed
- None
--------------------------------------------
**0.8.1**  
Release date : 2023/7/24
### Changed
- Change device name to 'NeuroXpace BCI'
### Added
- None
### Removed
- None
--------------------------------------------
**0.8.0**  
Release date : 2023/7/21
### Changed
- Modified relaxation score algorithm
### Added
- Add BCI signal quality detection
### Removed
- None
--------------------------------------------
**0.7.4**  
Release date : 2023/7/5
### Changed
- Fixed don't report practice events when bluetooth turn off when used startStopPractice interface.
### Added
- None
### Removed
- None
--------------------------------------------
**0.7.3**  
Release date : 2023/7/3
### Changed
- Optimize breath.
### Added
- None
### Removed
- None
--------------------------------------------
**0.7.2**  
Release date : 2023/7/3
### Changed
- Jason data is not optimized because the data is abnormal.
### Added
- None
### Removed
- None
--------------------------------------------
**0.7.1**  
Release date : 2023/7/3
### Changed
- None
### Added
- None
### Removed
- Remove NXBCIManager.addOnMindFulNessEvent function replaced by NXBCIManager.addOnPracticeEvent
--------------------------------------------
**0.7.0**  
Release date : 2023/6/29
### Changed
- Change algorithm of mindfulness score.
### Added
- Add NXAuthManager class to authorize SDK.
### Removed
- None
--------------------------------------------
**0.6.0**  
Release date : 2023/6/9
### Changed
- Algorithm optimization.
- Fixed bluetooth enabled failed when bluetooth was turn off.
- Change bluetooth search.
### Added
- None
### Removed
- None
--------------------------------------------
**0.5.1**  
Release date : 2023/5/29
### Changed
- Modify NXHeartRateManager class name to NXPPGManager.
### Added
- None
### Removed
- None
--------------------------------------------
**0.5.0**  
Release date : 2023/5/22
### Changed
- Modify public enum BCIPracticeEvent in NXBCIManager class.
- Modify function public void addOnPracticeEvent(UnityAction<BCIPracticeEvent, ***double***> action) to public void addOnPracticeEvent(UnityAction<BCIPracticeEvent, ***double[]***> action) in NXBCIManager class.
- Optimize AndroidJNI
### Added
- None
### Removed
- None
--------------------------------------------
**0.4.0**  
Release date : 2023/5/16
### Changed
- Modify function addOnPracticeEvent(UnityAction<int, double> action) to addOnPracticeEvent(UnityAction<BCIPracticeEvent, double> action) in NXBCIManager class.
### Added
- Add closed eyes detection.
### Removed
- None
--------------------------------------------
**0.3.3**  
Release date : 2023/5/8
### Changed
- Modify BCIPracticeEvent in NXBCIManager class.
### Added
- None
### Removed
- None
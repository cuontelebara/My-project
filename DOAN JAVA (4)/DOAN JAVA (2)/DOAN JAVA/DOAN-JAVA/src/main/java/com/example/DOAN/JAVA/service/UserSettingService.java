package com.example.DOAN.JAVA.service;

import com.example.DOAN.JAVA.model.User;
import com.example.DOAN.JAVA.model.UserSetting;
import com.example.DOAN.JAVA.repository.UserSettingRepository;
import lombok.RequiredArgsConstructor;
import org.springframework.stereotype.Service;

@Service
@RequiredArgsConstructor
public class UserSettingService {

    private final UserSettingRepository settingRepository;

    public UserSetting getSetting(User user) {
        return settingRepository.findByUser(user)
                .orElse(new UserSetting(null, user, 5_000_000, 1)); // mặc định
    }

    public void saveSetting(User user, UserSetting setting) {
        setting.setUser(user);
        settingRepository.findByUser(user).ifPresent(existing -> setting.setId(existing.getId()));
        settingRepository.save(setting);
    }
}

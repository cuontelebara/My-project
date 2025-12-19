package com.example.DOAN.JAVA.repository;

import com.example.DOAN.JAVA.model.User;
import com.example.DOAN.JAVA.model.UserSetting;
import org.springframework.data.jpa.repository.JpaRepository;

import java.util.Optional;

public interface UserSettingRepository extends JpaRepository<UserSetting, Long> {
    Optional<UserSetting> findByUser(User user);
}

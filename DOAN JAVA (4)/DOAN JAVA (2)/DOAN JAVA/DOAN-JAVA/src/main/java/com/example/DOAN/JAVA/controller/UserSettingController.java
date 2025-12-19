package com.example.DOAN.JAVA.controller;

import com.example.DOAN.JAVA.model.User;
import com.example.DOAN.JAVA.model.UserSetting;
import com.example.DOAN.JAVA.service.UserService;
import com.example.DOAN.JAVA.service.UserSettingService;
import lombok.RequiredArgsConstructor;
import org.springframework.stereotype.Controller;
import org.springframework.ui.Model;
import org.springframework.web.bind.annotation.*;

import java.security.Principal;

@Controller
@RequiredArgsConstructor
public class UserSettingController {

    private final UserService userService;
    private final UserSettingService settingService;

    @GetMapping("/settings")
    public String settingsPage(Model model, Principal principal) {
        User user = userService.findByEmail(principal.getName());
        model.addAttribute("setting", settingService.getSetting(user));
        return "settings";
    }

    @PostMapping("/settings")
    public String saveSettings(@ModelAttribute UserSetting setting, Principal principal) {
        User user = userService.findByEmail(principal.getName());
        settingService.saveSetting(user, setting);
        return "redirect:/settings?success";
    }
}

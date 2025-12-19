//package com.example.DOAN.JAVA.controller;
//
//import com.example.DOAN.JAVA.model.User;
//import com.example.DOAN.JAVA.service.PasswordResetService;
//import com.example.DOAN.JAVA.service.UserService;
//import jakarta.servlet.http.HttpServletRequest;
//import lombok.RequiredArgsConstructor;
//import org.springframework.stereotype.Controller;
//import org.springframework.ui.Model;
//import org.springframework.web.bind.annotation.GetMapping;
//import org.springframework.web.bind.annotation.PostMapping;
//import org.springframework.web.bind.annotation.RequestParam;
//
//@Controller
//@RequiredArgsConstructor
//public class PasswordResetController {
//    private final PasswordResetService resetService;
//    private final UserService userService;
//
//    @GetMapping("/forgot-password")
//    public String showForgotPassword() {
//        return "forgot-password";  // template Thymeleaf
//    }
//
//    @PostMapping("/forgot-password")
//    public String processForgotPassword(@RequestParam("email") String email,
//                                        HttpServletRequest request,
//                                        Model model) {
//        try {
//            String appUrl = request.getScheme() + "://" + request.getServerName() + ":" + request.getServerPort();
//            resetService.createPasswordResetToken(email, appUrl);
//            model.addAttribute("message", "✅ Đã gửi link đặt lại mật khẩu đến email của bạn.");
//        } catch (Exception e) {
//            model.addAttribute("error", "❌ " + e.getMessage());
//        }
//        return "forgot-password";
//    }
//
//    @GetMapping("/reset-password")
//    public String showResetPassword(@RequestParam("token") String token, Model model) {
//        try {
//            resetService.validatePasswordResetToken(token);
//            model.addAttribute("token", token);
//            return "reset-password";
//        } catch (Exception e) {
//            model.addAttribute("error", "❌ " + e.getMessage());
//            return "forgot-password";
//        }
//    }
//
//    @PostMapping("/reset-password")
//    public String processResetPassword(@RequestParam("token") String token,
//                                       @RequestParam("newPassword") String newPassword,
//                                       Model model) {
//        try {
//            User user = resetService.validatePasswordResetToken(token);
//            resetService.resetPassword(user, newPassword);
//            model.addAttribute("message", "✅ Mật khẩu đã được đặt lại. Bạn có thể đăng nhập ngay.");
//            return "login";
//        } catch (Exception e) {
//            model.addAttribute("error", "❌ " + e.getMessage());
//            model.addAttribute("token", token);
//            return "reset-password";
//        }
//    }
//}
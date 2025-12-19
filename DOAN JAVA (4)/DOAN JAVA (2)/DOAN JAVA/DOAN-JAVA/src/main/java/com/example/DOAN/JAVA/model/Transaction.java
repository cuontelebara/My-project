package com.example.DOAN.JAVA.model;

import jakarta.persistence.*;
import jakarta.validation.constraints.*;
import lombok.Getter;
import lombok.Setter;
import org.springframework.format.annotation.DateTimeFormat;

import java.time.LocalDate;

@Entity
@Getter
@Setter
public class Transaction {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private Long id;

    @NotBlank(message = "Mô tả không được để trống")
    private String description;

    @NotNull(message = "Số tiền không được bỏ trống")
    @Min(value = 1, message = "Số tiền phải lớn hơn 0")
    private Integer amount;

    @NotBlank(message = "Loại giao dịch không được để trống")
    private String type; // "INCOME" hoặc "EXPENSE"

    @NotNull(message = "Ngày không được để trống")
    @DateTimeFormat(pattern = "yyyy-MM-dd")
    private LocalDate date;

    @ManyToOne
    @JoinColumn(name = "user_id")
    private User user;
}

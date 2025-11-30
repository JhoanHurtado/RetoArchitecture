package com.cs.stream.stream_processor.stream_processor

import org.springframework.boot.autoconfigure.SpringBootApplication
import org.springframework.boot.runApplication

@SpringBootApplication(scanBasePackages = ["com.cs.stream"])
class StreamProcessorApplication

fun main(args: Array<String>) {
	runApplication<StreamProcessorApplication>(*args)
}
